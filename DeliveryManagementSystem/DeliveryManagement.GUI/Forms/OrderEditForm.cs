using DeliveryManagement.BLL;
using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>
/// Tạo mới / sửa đơn hàng. Gõ SĐT hoặc tên vào ô "Tìm khách hàng" để chọn nhanh người gửi đã lưu.
/// Phí vận chuyển được tính tự động (xem trước) mỗi khi đổi khu vực, loại hàng hoặc khối lượng;
/// khi lưu, server sẽ tính lại để đảm bảo chính xác.
/// </summary>
public sealed class OrderEditForm : Form
{
    private readonly OrderService _orders = new();
    private readonly CustomerService _customers = new();
    private readonly LookupService _lookup = new();
    private readonly Order? _existing;

    // ---- Người gửi ----
    private readonly TextBox _txtSearch = new() { MaxLength = 50, PlaceholderText = "Gõ SĐT hoặc tên để chọn nhanh..." };
    private readonly ListBox _lstSuggest = new()
    {
        Visible = false, BorderStyle = BorderStyle.FixedSingle, Font = FlatTheme.BaseFont, IntegralHeight = false
    };
    private readonly TextBox _txtSenderName = new() { MaxLength = 100 };
    private readonly TextBox _txtSenderPhone = new() { MaxLength = 20 };
    private readonly TextBox _txtSenderAddress = new() { MaxLength = 255, Multiline = true };

    // ---- Người nhận ----
    private readonly TextBox _txtReceiverName = new() { MaxLength = 100 };
    private readonly TextBox _txtReceiverPhone = new() { MaxLength = 20 };
    private readonly TextBox _txtReceiverAddress = new() { MaxLength = 255, Multiline = true };
    private readonly TextBox _txtNote = new() { MaxLength = 500, Multiline = true };

    // ---- Hàng hóa & cước ----
    private readonly ComboBox _cboZone = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _cboGoods = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _numWeight = new()
    {
        DecimalPlaces = 2, Minimum = 0.01m, Maximum = BusinessRules.MaxWeightKg, Value = 1m, Increment = 0.5m
    };
    private readonly NumericUpDown _numCod = new()
    {
        Minimum = 0, Maximum = BusinessRules.MaxCodAmount, ThousandsSeparator = true, Increment = 10000m
    };
    private readonly Label _lblFee = new()
    {
        AutoSize = false, BackColor = ColorTranslator.FromHtml("#EFF6FF"), ForeColor = FlatTheme.Primary,
        Font = FlatTheme.HeadingFont, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(14, 0, 0, 0),
        Text = "Phí vận chuyển: —"
    };

    private readonly Button _btnSave = new() { Text = "Lưu đơn hàng" };
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly System.Windows.Forms.Timer _suggestTimer = new() { Interval = 300 };
    private readonly Dictionary<string, Control> _fieldMap;

    private int? _senderId;
    private bool _filling;
    private bool _loaded;
    private int _feeVersion;
    private int _suggestVersion;

    /// <summary>Đơn hàng sau khi lưu thành công (có mã vận đơn và phí do server tính).</summary>
    public Order? SavedOrder { get; private set; }

    public OrderEditForm(Order? existing)
    {
        _existing = existing;

        Text = existing is null ? "Tạo đơn hàng mới" : $"Sửa đơn {existing.TrackingCode}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, 690);
        BackColor = Color.White;
        _errors.ContainerControl = this;

        BuildLayout();

        _fieldMap = new Dictionary<string, Control>
        {
            ["SenderName"] = _txtSenderName,
            ["SenderPhone"] = _txtSenderPhone,
            ["SenderAddress"] = _txtSenderAddress,
            ["ReceiverName"] = _txtReceiverName,
            ["ReceiverPhone"] = _txtReceiverPhone,
            ["ReceiverAddress"] = _txtReceiverAddress,
            ["ZoneId"] = _cboZone,
            ["GoodsTypeId"] = _cboGoods,
            ["WeightKg"] = _numWeight,
            ["CodAmount"] = _numCod,
            ["Note"] = _txtNote
        };

        WireEvents();
    }

    // ------------------------------------------------------------------
    // Bố cục
    // ------------------------------------------------------------------

    private void BuildLayout()
    {
        Controls.Add(new Label
        {
            Text = Text, Location = new Point(24, 16), Size = new Size(752, 32), Font = FlatTheme.TitleFont
        });

        Section("NGƯỜI GỬI", 24, 62);
        Section("NGƯỜI NHẬN", 416, 62);

        Field("Tìm khách hàng đã lưu", _txtSearch, 24, 88, 360);
        Field("Tên người gửi *", _txtSenderName, 24, 148, 360);
        Field("SĐT người gửi *", _txtSenderPhone, 24, 208, 360);
        Field("Địa chỉ người gửi *", _txtSenderAddress, 24, 268, 360, 56);

        Field("Tên người nhận *", _txtReceiverName, 416, 88, 360);
        Field("SĐT người nhận *", _txtReceiverPhone, 416, 148, 360);
        Field("Địa chỉ người nhận *", _txtReceiverAddress, 416, 208, 360, 56);
        Field("Ghi chú", _txtNote, 416, 268, 360, 56);

        Section("HÀNG HÓA & CƯỚC PHÍ", 24, 354);
        Field("Khu vực giao hàng *", _cboZone, 24, 380, 230);
        Field("Loại hàng *", _cboGoods, 270, 380, 230);
        Field("Khối lượng (kg) *", _numWeight, 516, 380, 130);
        Field("Tiền thu hộ COD (đ)", _numCod, 24, 446, 230);

        _lblFee.SetBounds(270, 468, 506, 50);
        Controls.Add(_lblFee);

        Controls.Add(new Label
        {
            Text = "* Bắt buộc. Phí vận chuyển = phí theo khu vực + phí vượt cân + phụ phí loại hàng.",
            Location = new Point(24, 560), Size = new Size(752, 22), ForeColor = FlatTheme.TextMuted,
            Font = FlatTheme.SmallFont
        });

        _btnSave.SetBounds(466, 622, 150, 46);
        _btnCancel.SetBounds(626, 622, 150, 46);
        FlatTheme.StylePrimaryButton(_btnSave);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        Controls.Add(_btnSave);
        Controls.Add(_btnCancel);

        // Danh sách gợi ý khách hàng nổi lên trên các ô bên dưới.
        _lstSuggest.SetBounds(24, 136, 360, 130);
        Controls.Add(_lstSuggest);
        _lstSuggest.BringToFront();

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;
    }

    private void Section(string text, int x, int y) => Controls.Add(new Label
    {
        Text = text, Location = new Point(x, y), AutoSize = true,
        ForeColor = FlatTheme.Primary, Font = FlatTheme.BoldFont
    });

    private void Field(string caption, Control control, int x, int y, int width, int height = 27)
    {
        Controls.Add(new Label
        {
            Text = caption, Location = new Point(x, y), AutoSize = true, ForeColor = FlatTheme.TextMuted
        });

        control.Font = FlatTheme.InputFont;
        if (control is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
        control.SetBounds(x, y + 22, width, height);
        Controls.Add(control);
    }

    // ------------------------------------------------------------------
    // Sự kiện
    // ------------------------------------------------------------------

    private void WireEvents()
    {
        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnSave.Click += BtnSave_Click;
        Load += async (_, _) => await InitializeDataAsync();

        // Xem trước phí khi đổi khu vực / loại hàng / khối lượng.
        _cboZone.SelectedIndexChanged += async (_, _) => { if (_loaded) await UpdateFeeAsync(); };
        _cboGoods.SelectedIndexChanged += async (_, _) => { if (_loaded) await UpdateFeeAsync(); };
        _numWeight.ValueChanged += async (_, _) => { if (_loaded) await UpdateFeeAsync(); };

        // Người dùng tự sửa SĐT người gửi thì không còn là khách hàng đã chọn từ danh sách nữa.
        _txtSenderPhone.TextChanged += (_, _) => { if (!_filling) _senderId = null; };

        // Gợi ý khách hàng (chờ 300ms sau lần gõ cuối để tránh truy vấn liên tục).
        _txtSearch.TextChanged += (_, _) =>
        {
            _suggestTimer.Stop();
            if (!_filling) _suggestTimer.Start();
        };
        _suggestTimer.Tick += async (_, _) =>
        {
            _suggestTimer.Stop();
            await SearchCustomersAsync();
        };
        _txtSearch.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Down && _lstSuggest.Visible && _lstSuggest.Items.Count > 0)
            {
                _lstSuggest.Focus();
                _lstSuggest.SelectedIndex = 0;
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Escape && _lstSuggest.Visible)
            {
                _lstSuggest.Visible = false;
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        };
        _lstSuggest.MouseClick += (_, _) => SelectSuggestedCustomer();
        _lstSuggest.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                SelectSuggestedCustomer();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
            else if (e.KeyCode == Keys.Escape)
            {
                _lstSuggest.Visible = false;
                _txtSearch.Focus();
                e.Handled = true;
            }
        };
        _lstSuggest.Leave += (_, _) => _lstSuggest.Visible = false;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _suggestTimer.Dispose();
        base.Dispose(disposing);
    }

    // ------------------------------------------------------------------
    // Nạp dữ liệu ban đầu
    // ------------------------------------------------------------------

    private async Task InitializeDataAsync()
    {
        try
        {
            var zones = await _lookup.GetZonesAsync();
            var goods = await _lookup.GetGoodsTypesAsync();
            if (IsDisposed) return;

            _cboZone.DisplayMember = "ZoneName";
            _cboZone.ValueMember = "ZoneId";
            _cboZone.DataSource = zones;

            _cboGoods.DisplayMember = "Name";
            _cboGoods.ValueMember = "GoodsTypeId";
            _cboGoods.DataSource = goods;

            if (_existing != null) FillFrom(_existing);

            _loaded = true;
            await UpdateFeeAsync();
            _txtSearch.Focus();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            UiMessage.ShowError(this, ex);
            DialogResult = DialogResult.Cancel;
        }
    }

    private void FillFrom(Order o)
    {
        _filling = true;

        _senderId = o.SenderId;
        _txtSenderName.Text = o.SenderName;
        _txtSenderPhone.Text = o.SenderPhone;
        _txtSenderAddress.Text = o.SenderAddress;
        _txtReceiverName.Text = o.ReceiverName;
        _txtReceiverPhone.Text = o.ReceiverPhone;
        _txtReceiverAddress.Text = o.ReceiverAddress;
        _txtNote.Text = o.Note ?? string.Empty;

        _cboZone.SelectedValue = o.ZoneId;
        _cboGoods.SelectedValue = o.GoodsTypeId;
        _numWeight.Value = Math.Clamp(o.WeightKg, _numWeight.Minimum, _numWeight.Maximum);
        _numCod.Value = Math.Clamp(o.CodAmount, _numCod.Minimum, _numCod.Maximum);

        _filling = false;
    }

    // ------------------------------------------------------------------
    // Gợi ý khách hàng
    // ------------------------------------------------------------------

    private async Task SearchCustomersAsync()
    {
        var keyword = _txtSearch.Text.Trim();
        if (keyword.Length < 2)
        {
            _lstSuggest.Visible = false;
            return;
        }

        var version = ++_suggestVersion;

        try
        {
            var customers = await _customers.SearchQuickAsync(keyword);
            if (version != _suggestVersion || IsDisposed) return;

            _lstSuggest.Items.Clear();
            _lstSuggest.Items.AddRange(customers.Cast<object>().ToArray());
            _lstSuggest.Height = Math.Min(130, customers.Count * 22 + 6);
            _lstSuggest.Visible = customers.Count > 0;
            _lstSuggest.BringToFront();
        }
        catch
        {
            // Gợi ý chỉ là tiện ích: lỗi thì im lặng, người dùng vẫn nhập tay được.
            if (!IsDisposed) _lstSuggest.Visible = false;
        }
    }

    private void SelectSuggestedCustomer()
    {
        if (_lstSuggest.SelectedItem is not Customer customer) return;

        _filling = true;
        _senderId = customer.CustomerId;
        _txtSenderName.Text = customer.FullName;
        _txtSenderPhone.Text = customer.Phone;
        _txtSenderAddress.Text = customer.Address;
        _txtSearch.Text = string.Empty;
        _filling = false;

        _lstSuggest.Visible = false;
        _txtReceiverName.Focus();
    }

    // ------------------------------------------------------------------
    // Phí vận chuyển (xem trước)
    // ------------------------------------------------------------------

    private async Task UpdateFeeAsync()
    {
        if (_cboZone.SelectedValue is not int zoneId || _cboGoods.SelectedValue is not int goodsId)
        {
            _lblFee.Text = "Phí vận chuyển: —";
            return;
        }

        var version = ++_feeVersion;

        try
        {
            var fee = await _orders.CalculateFeeAsync(zoneId, goodsId, _numWeight.Value);
            if (version != _feeVersion || IsDisposed) return;
            _lblFee.Text = $"Phí vận chuyển: {UiFormat.Money(fee)}";
        }
        catch (Exception ex)
        {
            if (version == _feeVersion && !IsDisposed)
                _lblFee.Text = "Phí vận chuyển: — (" + ErrorMessageHelper.ToUserMessage(ex) + ")";
        }
    }

    // ------------------------------------------------------------------
    // Lưu
    // ------------------------------------------------------------------

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        _errors.Clear();
        _btnSave.Enabled = false;

        try
        {
            var order = new Order
            {
                OrderId = _existing?.OrderId ?? 0,
                SenderId = _senderId,
                SenderName = _txtSenderName.Text,
                SenderPhone = _txtSenderPhone.Text,
                SenderAddress = _txtSenderAddress.Text,
                ReceiverName = _txtReceiverName.Text,
                ReceiverPhone = _txtReceiverPhone.Text,
                ReceiverAddress = _txtReceiverAddress.Text,
                ZoneId = _cboZone.SelectedValue is int zoneId ? zoneId : 0,
                GoodsTypeId = _cboGoods.SelectedValue is int goodsId ? goodsId : 0,
                WeightKg = _numWeight.Value,
                CodAmount = _numCod.Value,
                Note = _txtNote.Text
            };

            SavedOrder = _existing is null
                ? await _orders.CreateAsync(order)
                : await _orders.UpdateAsync(order);

            DialogResult = DialogResult.OK;
        }
        catch (ValidationException ex)
        {
            Control? first = null;
            foreach (var (field, message) in ex.Errors)
            {
                if (!_fieldMap.TryGetValue(field, out var control)) continue;
                _errors.SetError(control, message);
                first ??= control;
            }

            first?.Focus();
            if (first is null) UiMessage.ShowError(this, ex);
        }
        catch (Exception ex)
        {
            UiMessage.ShowError(this, ex);
        }
        finally
        {
            if (!IsDisposed) _btnSave.Enabled = true;
        }
    }
}

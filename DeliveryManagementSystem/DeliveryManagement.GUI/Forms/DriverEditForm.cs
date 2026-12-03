using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Thêm / sửa tài xế. Khi thêm mới có thể tạo luôn tài khoản đăng nhập (vai trò Tài xế).</summary>
public sealed class DriverEditForm : Form
{
    private readonly DriverService _drivers = new();
    private readonly LookupService _lookup = new();
    private readonly Driver? _existing;

    private readonly TextBox _txtName = new() { MaxLength = 100 };
    private readonly TextBox _txtPhone = new() { MaxLength = 20 };
    private readonly TextBox _txtIdCard = new() { MaxLength = 20 };
    private readonly TextBox _txtPlate = new() { MaxLength = 20 };
    private readonly TextBox _txtVehicle = new() { MaxLength = 50, PlaceholderText = "VD: Xe máy, Xe tải nhỏ" };
    private readonly ComboBox _cboZone = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly CheckBox _chkAccount = new() { Text = "Tạo tài khoản đăng nhập cho tài xế này", AutoSize = true };
    private readonly TextBox _txtUsername = new() { MaxLength = 50, Enabled = false };
    private readonly TextBox _txtPassword = new() { MaxLength = 100, UseSystemPasswordChar = true, Enabled = false };
    private readonly Button _btnSave = new() { Text = "Lưu" };
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly Dictionary<string, Control> _fieldMap;

    /// <summary>Tài xế sau khi lưu (có mã TXxxx nếu thêm mới).</summary>
    public Driver? SavedDriver { get; private set; }

    public DriverEditForm(Driver? existing)
    {
        _existing = existing;

        Text = existing is null ? "Thêm tài xế" : $"Sửa tài xế {existing.DriverCode}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.White;
        _errors.ContainerControl = this;

        Controls.Add(new Label
        {
            Text = Text, Location = new Point(24, 16), Size = new Size(592, 32), Font = FlatTheme.TitleFont
        });

        Field("Họ tên *", _txtName, 24, 62, 280);
        Field("Số điện thoại *", _txtPhone, 336, 62, 280);
        Field("Số CCCD / CMND", _txtIdCard, 24, 122, 280);
        Field("Biển số xe *", _txtPlate, 336, 122, 280);
        Field("Loại xe", _txtVehicle, 24, 182, 280);
        Field("Khu vực phụ trách", _cboZone, 336, 182, 280);

        var buttonTop = 262;
        if (existing is null)
        {
            _chkAccount.Location = new Point(24, 250);
            Controls.Add(_chkAccount);
            Field("Tên đăng nhập", _txtUsername, 24, 282, 280);
            Field("Mật khẩu (≥ 8 ký tự, chữ và số)", _txtPassword, 336, 282, 280);
            buttonTop = 372;
        }

        _btnSave.SetBounds(316, buttonTop, 150, 44);
        _btnCancel.SetBounds(476, buttonTop, 140, 44);
        FlatTheme.StylePrimaryButton(_btnSave);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        Controls.Add(_btnSave);
        Controls.Add(_btnCancel);

        ClientSize = new Size(640, buttonTop + 68);
        AcceptButton = _btnSave;
        CancelButton = _btnCancel;

        _fieldMap = new Dictionary<string, Control>
        {
            ["FullName"] = _txtName,
            ["Phone"] = _txtPhone,
            ["IdCardNumber"] = _txtIdCard,
            ["LicensePlate"] = _txtPlate,
            ["VehicleType"] = _txtVehicle,
            ["Username"] = _txtUsername,
            ["Password"] = _txtPassword
        };

        _chkAccount.CheckedChanged += (_, _) =>
        {
            _txtUsername.Enabled = _chkAccount.Checked;
            _txtPassword.Enabled = _chkAccount.Checked;
        };
        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnSave.Click += BtnSave_Click;
        Load += async (_, _) => await InitializeAsync();
    }

    private void Field(string caption, Control control, int x, int y, int width)
    {
        Controls.Add(new Label { Text = caption, Location = new Point(x, y), AutoSize = true, ForeColor = FlatTheme.TextMuted });
        control.Font = FlatTheme.InputFont;
        if (control is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
        control.SetBounds(x, y + 22, width, 27);
        Controls.Add(control);
    }

    private async Task InitializeAsync()
    {
        try
        {
            var zones = await _lookup.GetZonesAsync();
            if (IsDisposed) return;

            // Mục đầu tiên (ZoneId = 0) nghĩa là không cố định khu vực.
            var items = new List<Zone> { new() { ZoneId = 0, ZoneName = "(Không cố định)" } };
            items.AddRange(zones);

            _cboZone.DisplayMember = "ZoneName";
            _cboZone.ValueMember = "ZoneId";
            _cboZone.DataSource = items;

            if (_existing != null)
            {
                _txtName.Text = _existing.FullName;
                _txtPhone.Text = _existing.Phone;
                _txtIdCard.Text = _existing.IdCardNumber ?? string.Empty;
                _txtPlate.Text = _existing.LicensePlate;
                _txtVehicle.Text = _existing.VehicleType ?? string.Empty;
                _cboZone.SelectedValue = _existing.ZoneId ?? 0;
            }

            _txtName.Focus();
        }
        catch (Exception ex)
        {
            if (IsDisposed) return;
            UiMessage.ShowError(this, ex);
            DialogResult = DialogResult.Cancel;
        }
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        _errors.Clear();
        _btnSave.Enabled = false;

        try
        {
            var zoneId = _cboZone.SelectedValue is int z ? z : 0;
            var driver = new Driver
            {
                DriverId = _existing?.DriverId ?? 0,
                UserId = _existing?.UserId,
                FullName = _txtName.Text,
                Phone = _txtPhone.Text,
                IdCardNumber = _txtIdCard.Text,
                LicensePlate = _txtPlate.Text,
                VehicleType = _txtVehicle.Text,
                ZoneId = zoneId > 0 ? zoneId : null
            };

            if (_existing is null)
            {
                var wantAccount = _chkAccount.Checked;
                SavedDriver = await _drivers.CreateAsync(driver,
                    wantAccount ? _txtUsername.Text : null,
                    wantAccount ? _txtPassword.Text : null);
            }
            else
            {
                await _drivers.UpdateAsync(driver);
                SavedDriver = driver;
            }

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

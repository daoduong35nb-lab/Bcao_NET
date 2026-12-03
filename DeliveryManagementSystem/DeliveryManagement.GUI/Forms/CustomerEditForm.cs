using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Thêm / sửa khách hàng.</summary>
public sealed class CustomerEditForm : Form
{
    private readonly CustomerService _customers = new();
    private readonly Customer? _existing;

    private readonly TextBox _txtName = new() { MaxLength = 100 };
    private readonly TextBox _txtPhone = new() { MaxLength = 20 };
    private readonly TextBox _txtEmail = new() { MaxLength = 100 };
    private readonly TextBox _txtAddress = new() { MaxLength = 255, Multiline = true };
    private readonly TextBox _txtNote = new() { MaxLength = 255, Multiline = true };
    private readonly Button _btnSave = new() { Text = "Lưu" };
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };
    private readonly Dictionary<string, Control> _fieldMap;

    /// <summary>Khách hàng sau khi lưu (có mã KHxxxx nếu thêm mới).</summary>
    public Customer? SavedCustomer { get; private set; }

    public CustomerEditForm(Customer? existing)
    {
        _existing = existing;

        Text = existing is null ? "Thêm khách hàng" : $"Sửa khách hàng {existing.CustomerCode}";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(560, 470);
        BackColor = Color.White;
        _errors.ContainerControl = this;

        Controls.Add(new Label
        {
            Text = Text, Location = new Point(24, 16), Size = new Size(512, 32), Font = FlatTheme.TitleFont
        });

        Field("Tên khách hàng *", _txtName, 24, 62, 512, 27);
        Field("Số điện thoại *", _txtPhone, 24, 122, 246, 27);
        Field("Email", _txtEmail, 290, 122, 246, 27);
        Field("Địa chỉ *", _txtAddress, 24, 182, 512, 56);
        Field("Ghi chú", _txtNote, 24, 262, 512, 56);

        _btnSave.SetBounds(276, 392, 140, 44);
        _btnCancel.SetBounds(426, 392, 110, 44);
        FlatTheme.StylePrimaryButton(_btnSave);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        Controls.Add(_btnSave);
        Controls.Add(_btnCancel);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;

        _fieldMap = new Dictionary<string, Control>
        {
            ["FullName"] = _txtName,
            ["Phone"] = _txtPhone,
            ["Email"] = _txtEmail,
            ["Address"] = _txtAddress,
            ["Note"] = _txtNote
        };

        if (existing != null)
        {
            _txtName.Text = existing.FullName;
            _txtPhone.Text = existing.Phone;
            _txtEmail.Text = existing.Email ?? string.Empty;
            _txtAddress.Text = existing.Address;
            _txtNote.Text = existing.Note ?? string.Empty;
        }

        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnSave.Click += BtnSave_Click;
        Shown += (_, _) => _txtName.Focus();
    }

    private void Field(string caption, Control control, int x, int y, int width, int height)
    {
        Controls.Add(new Label { Text = caption, Location = new Point(x, y), AutoSize = true, ForeColor = FlatTheme.TextMuted });
        control.Font = FlatTheme.InputFont;
        if (control is TextBox box) box.BorderStyle = BorderStyle.FixedSingle;
        control.SetBounds(x, y + 22, width, height);
        Controls.Add(control);
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        _errors.Clear();
        _btnSave.Enabled = false;

        try
        {
            var customer = new Customer
            {
                CustomerId = _existing?.CustomerId ?? 0,
                FullName = _txtName.Text,
                Phone = _txtPhone.Text,
                Email = _txtEmail.Text,
                Address = _txtAddress.Text,
                Note = _txtNote.Text
            };

            if (_existing is null)
            {
                SavedCustomer = await _customers.CreateAsync(customer);
            }
            else
            {
                await _customers.UpdateAsync(customer);
                SavedCustomer = customer;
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

using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Hộp thoại đổi mật khẩu của người dùng đang đăng nhập.</summary>
public sealed class ChangePasswordForm : Form
{
    private readonly AuthService _auth = new();
    private readonly TextBox _txtOld = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly TextBox _txtNew = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly TextBox _txtConfirm = new() { UseSystemPasswordChar = true, MaxLength = 100 };
    private readonly Button _btnSave = new() { Text = "Lưu thay đổi" };
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private readonly ErrorProvider _errors = new() { BlinkStyle = ErrorBlinkStyle.NeverBlink };

    public ChangePasswordForm()
    {
        Text = "Đổi mật khẩu";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(400, 330);
        BackColor = Color.White;
        _errors.ContainerControl = this;

        AddRow("Mật khẩu hiện tại", _txtOld, 20);
        AddRow("Mật khẩu mới (tối thiểu 8 ký tự, gồm chữ và số)", _txtNew, 96);
        AddRow("Nhập lại mật khẩu mới", _txtConfirm, 172);

        _btnSave.SetBounds(24, 264, 170, 42);
        _btnCancel.SetBounds(206, 264, 170, 42);
        FlatTheme.StylePrimaryButton(_btnSave);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        Controls.Add(_btnSave);
        Controls.Add(_btnCancel);

        AcceptButton = _btnSave;
        CancelButton = _btnCancel;

        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnSave.Click += BtnSave_Click;
    }

    private void AddRow(string caption, TextBox box, int top)
    {
        Controls.Add(new Label
        {
            Text = caption, Location = new Point(24, top), AutoSize = true, ForeColor = FlatTheme.TextMuted
        });

        box.Location = new Point(24, top + 24);
        box.Width = 352;
        FlatTheme.StyleInput(box);
        Controls.Add(box);
    }

    private async void BtnSave_Click(object? sender, EventArgs e)
    {
        _errors.Clear();
        _btnSave.Enabled = false;

        try
        {
            await _auth.ChangePasswordAsync(_txtOld.Text, _txtNew.Text, _txtConfirm.Text);
            UiMessage.ShowInfo(this, "Đổi mật khẩu thành công.");
            DialogResult = DialogResult.OK;
        }
        catch (ValidationException ex)
        {
            foreach (var (field, message) in ex.Errors)
            {
                var target = field switch
                {
                    "OldPassword" => _txtOld,
                    "ConfirmPassword" => _txtConfirm,
                    _ => _txtNew
                };
                _errors.SetError(target, message);
            }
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

using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DAL;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _auth = new();

    private bool _dragging;
    private Point _dragCursorStart;
    private Point _dragFormStart;

    public LoginForm()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        FlatTheme.StylePrimaryButton(btnLogin);
        FlatTheme.StyleInput(txtUsername);
        FlatTheme.StyleInput(txtPassword);

        // Form không có thanh tiêu đề: cho phép kéo cửa sổ bằng cách giữ chuột trên nền.
        foreach (var control in new Control[] { pnlBrand, lblLogo, lblBrandTitle, lblBrandSub, pnlForm, lblWelcome, lblHint })
            EnableDrag(control);

        lblClose.Click += (_, _) => CancelAndClose();
        lblClose.MouseEnter += (_, _) => lblClose.ForeColor = FlatTheme.Danger;
        lblClose.MouseLeave += (_, _) => lblClose.ForeColor = FlatTheme.TextMuted;

        chkShowPassword.CheckedChanged += (_, _) => txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        btnLogin.Click += BtnLogin_Click;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) CancelAndClose(); };
        Shown += LoginForm_Shown;
    }

    private void CancelAndClose()
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private async void LoginForm_Shown(object? sender, EventArgs e)
    {
        txtUsername.Focus();

        var connected = await DbConnectionFactory.TestConnectionAsync();
        if (IsDisposed) return;

        lblDbStatus.ForeColor = connected ? FlatTheme.Success : FlatTheme.Danger;
        lblDbStatus.Text = connected
            ? "● Đã kết nối cơ sở dữ liệu"
            : "● Không kết nối được cơ sở dữ liệu. Hãy kiểm tra SQL Server và file appsettings.json.";
    }

    private async void BtnLogin_Click(object? sender, EventArgs e)
    {
        errorProvider.Clear();
        lblError.Text = string.Empty;
        SetBusy(true);

        try
        {
            await _auth.LoginAsync(txtUsername.Text, txtPassword.Text);
            DialogResult = DialogResult.OK;
        }
        catch (ValidationException ex)
        {
            foreach (var (field, message) in ex.Errors)
            {
                var target = field == "Password" ? txtPassword : txtUsername;
                errorProvider.SetError(target, message);
            }
        }
        catch (Exception ex)
        {
            if (!ErrorMessageHelper.IsExpected(ex)) Logger.Error(ex, "Đăng nhập");
            lblError.Text = ErrorMessageHelper.ToUserMessage(ex);

            txtPassword.Clear();
            txtPassword.Focus();
        }
        finally
        {
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void SetBusy(bool busy)
    {
        btnLogin.Enabled = !busy;
        txtUsername.Enabled = !busy;
        txtPassword.Enabled = !busy;
        btnLogin.Text = busy ? "ĐANG ĐĂNG NHẬP..." : "ĐĂNG NHẬP";
    }

    private void EnableDrag(Control control)
    {
        control.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left) return;
            _dragging = true;
            _dragCursorStart = Cursor.Position;
            _dragFormStart = Location;
        };

        control.MouseMove += (_, _) =>
        {
            if (!_dragging) return;
            var now = Cursor.Position;
            Location = new Point(_dragFormStart.X + now.X - _dragCursorStart.X,
                                 _dragFormStart.Y + now.Y - _dragCursorStart.Y);
        };

        control.MouseUp += (_, _) => _dragging = false;
    }
}

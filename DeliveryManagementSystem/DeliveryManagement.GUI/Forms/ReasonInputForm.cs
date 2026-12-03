using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Forms;

/// <summary>Hộp thoại nhập lý do (giao thất bại, hoàn hàng, hủy đơn...).</summary>
public sealed class ReasonInputForm : Form
{
    private readonly TextBox _txtReason = new()
    {
        Multiline = true, MaxLength = 255, ScrollBars = ScrollBars.Vertical
    };

    private readonly Label _lblError = new() { ForeColor = FlatTheme.Danger, AutoSize = false };
    private readonly Button _btnOk = new() { Text = "Xác nhận" };
    private readonly Button _btnCancel = new() { Text = "Hủy" };
    private readonly bool _required;

    public string? Reason { get; private set; }

    private ReasonInputForm(string title, string prompt, bool required)
    {
        _required = required;

        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(440, 250);
        BackColor = Color.White;

        Controls.Add(new Label
        {
            Text = prompt, Location = new Point(24, 20), Size = new Size(392, 22), ForeColor = FlatTheme.TextMuted
        });

        _txtReason.SetBounds(24, 48, 392, 100);
        _txtReason.Font = FlatTheme.InputFont;
        _txtReason.BorderStyle = BorderStyle.FixedSingle;
        Controls.Add(_txtReason);

        _lblError.SetBounds(24, 154, 392, 22);
        Controls.Add(_lblError);

        _btnOk.SetBounds(24, 190, 192, 42);
        _btnCancel.SetBounds(224, 190, 192, 42);
        FlatTheme.StylePrimaryButton(_btnOk);
        FlatTheme.StyleSecondaryButton(_btnCancel);
        Controls.Add(_btnOk);
        Controls.Add(_btnCancel);

        // Ô nhiều dòng: Enter xuống dòng bình thường; Esc = Hủy.
        CancelButton = _btnCancel;
        _btnCancel.Click += (_, _) => DialogResult = DialogResult.Cancel;
        _btnOk.Click += (_, _) => Confirm();
        Shown += (_, _) => _txtReason.Focus();
    }

    private void Confirm()
    {
        var text = _txtReason.Text.Trim();
        if (_required && text.Length == 0)
        {
            _lblError.Text = "Vui lòng nhập lý do.";
            _txtReason.Focus();
            return;
        }

        Reason = text;
        DialogResult = DialogResult.OK;
    }

    /// <summary>Hiện hộp thoại; trả về lý do đã nhập, hoặc null nếu người dùng bấm Hủy.</summary>
    public static string? Ask(IWin32Window? owner, string title, string prompt, bool required = true)
    {
        using var form = new ReasonInputForm(title, prompt, required);
        return form.ShowDialog(owner) == DialogResult.OK ? form.Reason : null;
    }
}

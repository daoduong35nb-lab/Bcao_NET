using DeliveryManagement.BLL.Exceptions;

namespace DeliveryManagement.GUI.Helpers;

/// <summary>Hộp thoại thông báo thống nhất. Lỗi hệ thống được ghi log, người dùng chỉ thấy thông báo thân thiện.</summary>
internal static class UiMessage
{
    private const string Caption = "Hệ thống Quản lý Giao hàng";

    public static void ShowError(IWin32Window? owner, Exception ex)
    {
        var expected = ErrorMessageHelper.IsExpected(ex);
        if (!expected) Logger.Error(ex);

        MessageBox.Show(owner, ErrorMessageHelper.ToUserMessage(ex), Caption,
            MessageBoxButtons.OK, expected ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
    }

    public static void ShowInfo(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, Caption, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static bool Confirm(IWin32Window? owner, string message) =>
        MessageBox.Show(owner, message, Caption, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
}

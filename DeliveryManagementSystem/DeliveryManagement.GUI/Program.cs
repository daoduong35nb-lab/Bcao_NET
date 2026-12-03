using System.Globalization;
using DeliveryManagement.DAL;
using DeliveryManagement.GUI.Forms;
using DeliveryManagement.GUI.Helpers;

namespace DeliveryManagement.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Định dạng ngày, số, tiền theo chuẩn Việt Nam cho toàn ứng dụng.
        CultureInfo.DefaultThreadCurrentCulture = UiFormat.Vi;
        CultureInfo.DefaultThreadCurrentUICulture = UiFormat.Vi;
        Thread.CurrentThread.CurrentCulture = UiFormat.Vi;
        Thread.CurrentThread.CurrentUICulture = UiFormat.Vi;

        // Bắt mọi lỗi chưa xử lý để ứng dụng không "chết" đột ngột.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => UiMessage.ShowError(null, e.Exception);
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex) Logger.Error(ex, "UnhandledException");
        };

        try
        {
            DbConnectionFactory.Initialize(AppSettings.GetConnectionString());
        }
        catch (Exception ex)
        {
            Logger.Error(ex, "Đọc cấu hình");
            MessageBox.Show(
                "Không đọc được cấu hình kết nối CSDL.\n\n" + ex.Message +
                "\n\nHãy kiểm tra file appsettings.json cạnh file chạy.",
                "Hệ thống Quản lý Giao hàng", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        // Vòng lặp: Đăng nhập -> Màn hình chính -> (Đăng xuất) -> quay lại Đăng nhập.
        while (true)
        {
            using (var login = new LoginForm())
            {
                if (login.ShowDialog() != DialogResult.OK) break;
            }

            using var main = new MainForm();
            Application.Run(main);

            if (!main.LogoutRequested) break;
        }
    }
}

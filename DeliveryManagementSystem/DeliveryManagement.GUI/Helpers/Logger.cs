namespace DeliveryManagement.GUI.Helpers;

/// <summary>Ghi log lỗi ra file trong %LocalAppData%\DeliveryManagement\logs (không bao giờ ném lỗi).</summary>
internal static class Logger
{
    public static void Error(Exception ex, string? context = null)
    {
        try
        {
            var dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "DeliveryManagement", "logs");
            Directory.CreateDirectory(dir);

            var file = Path.Combine(dir, $"error-{DateTime.Now:yyyyMMdd}.log");
            File.AppendAllText(file, $"[{DateTime.Now:HH:mm:ss}] {context}{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
            // Ghi log thất bại thì bỏ qua.
        }
    }
}

using System.Text.Json;

namespace DeliveryManagement.GUI.Helpers;

/// <summary>Đọc appsettings.json (cạnh file chạy) bằng System.Text.Json, không cần thư viện ngoài.</summary>
internal static class AppSettings
{
    public static string GetConnectionString(string name = "DefaultConnection")
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(path))
            throw new FileNotFoundException("Không tìm thấy file cấu hình appsettings.json.", path);

        using var doc = JsonDocument.Parse(File.ReadAllText(path), new JsonDocumentOptions
        {
            CommentHandling = JsonCommentHandling.Skip,
            AllowTrailingCommas = true
        });

        if (doc.RootElement.TryGetProperty("ConnectionStrings", out var section) &&
            section.TryGetProperty(name, out var value) &&
            value.GetString() is { Length: > 0 } connectionString)
        {
            return connectionString;
        }

        throw new InvalidOperationException($"Thiếu chuỗi kết nối \"{name}\" trong appsettings.json.");
    }
}

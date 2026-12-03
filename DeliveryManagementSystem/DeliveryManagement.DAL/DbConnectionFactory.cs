using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL;

/// <summary>
/// Nơi duy nhất tạo kết nối CSDL. Gọi <see cref="Initialize"/> một lần khi ứng dụng khởi động
/// (GUI đọc chuỗi kết nối từ appsettings.json rồi truyền vào đây).
/// </summary>
public static class DbConnectionFactory
{
    private static string? _connectionString;

    public static string ConnectionString =>
        _connectionString ?? throw new InvalidOperationException(
            "Chưa khởi tạo chuỗi kết nối. Hãy gọi DbConnectionFactory.Initialize(...) khi ứng dụng khởi động.");

    public static void Initialize(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
            throw new ArgumentException("Chuỗi kết nối không được để trống.", nameof(connectionString));

        _connectionString = connectionString;
    }

    public static SqlConnection Create() => new(ConnectionString);

    /// <summary>Kiểm tra nhanh kết nối (dùng ở màn hình đăng nhập / khởi động).</summary>
    public static async Task<bool> TestConnectionAsync()
    {
        try
        {
            await using var conn = Create();
            await conn.OpenAsync();
            return true;
        }
        catch (SqlException)
        {
            return false;
        }
    }
}

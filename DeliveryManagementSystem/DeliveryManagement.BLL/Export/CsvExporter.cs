using System.Text;
using DeliveryManagement.BLL.Exceptions;

namespace DeliveryManagement.BLL.Export;

/// <summary>
/// Ghi file CSV UTF-8 có BOM (Excel đọc đúng tiếng Việt). Có chống "CSV injection":
/// ô văn bản bắt đầu bằng = + - @ sẽ được thêm dấu ' phía trước.
/// </summary>
internal static class CsvExporter
{
    public static async Task WriteAsync(
        string filePath, IReadOnlyList<string> headers, IEnumerable<IReadOnlyList<string>> rows)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new BusinessException("Vui lòng chọn đường dẫn file cần xuất.");

        var dir = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (dir is null || !Directory.Exists(dir))
            throw new BusinessException("Thư mục lưu file không tồn tại.");

        try
        {
            await using var stream = new FileStream(filePath, FileMode.Create, FileAccess.Write,
                FileShare.Read, 4096, useAsync: true);
            await using var writer = new StreamWriter(stream, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));

            await writer.WriteLineAsync(string.Join(",", headers.Select(Escape)));
            foreach (var row in rows)
                await writer.WriteLineAsync(string.Join(",", row.Select(Escape)));
        }
        catch (UnauthorizedAccessException)
        {
            throw new BusinessException("Không có quyền ghi vào đường dẫn đã chọn.");
        }
        catch (IOException ex)
        {
            throw new BusinessException("Không thể ghi file (file có thể đang được mở bởi chương trình khác): " + ex.Message, ex);
        }
    }

    /// <summary>Ô văn bản thường, đã vô hiệu hóa công thức.</summary>
    public static string Text(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value[0] is '=' or '+' or '-' or '@' or '\t' or '\r' ? "'" + value : value;
    }

    /// <summary>Số điện thoại: giữ số 0 đầu khi mở bằng Excel (chỉ áp dụng cho chuỗi toàn chữ số).</summary>
    public static string Phone(string? value)
    {
        if (string.IsNullOrEmpty(value)) return string.Empty;
        return value.All(char.IsDigit) ? $"=\"{value}\"" : Text(value);
    }

    private static string Escape(string value)
    {
        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) < 0) return value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}

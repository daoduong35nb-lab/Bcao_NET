using DeliveryManagement.DAL;

namespace DeliveryManagement.BLL.Exceptions;

/// <summary>Đổi ngoại lệ bất kỳ thành thông báo an toàn, thân thiện để GUI hiển thị (không lộ chi tiết SQL).</summary>
public static class ErrorMessageHelper
{
    public static string ToUserMessage(Exception ex) => ex switch
    {
        BusinessException b => b.Message,
        DataAccessException d when d.IsDuplicateKey =>
            "Dữ liệu bị trùng lặp: đã tồn tại bản ghi có cùng giá trị duy nhất.",
        DataAccessException d when d.IsForeignKeyViolation =>
            "Không thể thực hiện vì dữ liệu đang được sử dụng ở nơi khác.",
        DataAccessException =>
            "Không thể truy cập cơ sở dữ liệu. Vui lòng kiểm tra kết nối và thử lại.",
        _ => "Đã xảy ra lỗi không mong muốn. Vui lòng thử lại hoặc liên hệ quản trị viên."
    };

    /// <summary>true nếu là lỗi "dự kiến" (nghiệp vụ); lỗi còn lại nên được ghi log.</summary>
    public static bool IsExpected(Exception ex) => ex is BusinessException;
}

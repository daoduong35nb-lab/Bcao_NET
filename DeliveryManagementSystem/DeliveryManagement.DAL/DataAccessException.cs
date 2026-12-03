using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL;

/// <summary>Ngoại lệ chuẩn hóa của tầng DAL, giúp BLL/GUI không phụ thuộc trực tiếp vào SqlException.</summary>
public class DataAccessException : Exception
{
    public int? SqlErrorNumber { get; }

    /// <summary>Vi phạm ràng buộc UNIQUE / PRIMARY KEY.</summary>
    public bool IsDuplicateKey => SqlErrorNumber is 2627 or 2601;

    /// <summary>Vi phạm khóa ngoại (xóa/sửa dữ liệu đang được tham chiếu).</summary>
    public bool IsForeignKeyViolation => SqlErrorNumber == 547;

    public DataAccessException(string message, Exception? inner = null, int? sqlErrorNumber = null)
        : base(message, inner)
    {
        SqlErrorNumber = sqlErrorNumber;
    }

    public static DataAccessException From(SqlException ex) =>
        new("Lỗi truy cập cơ sở dữ liệu: " + ex.Message, ex, ex.Number);
}

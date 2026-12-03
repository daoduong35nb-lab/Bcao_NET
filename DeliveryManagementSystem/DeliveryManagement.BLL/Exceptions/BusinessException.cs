namespace DeliveryManagement.BLL.Exceptions;

/// <summary>Lỗi nghiệp vụ: thông báo (Message) đã là tiếng Việt, có thể hiển thị trực tiếp cho người dùng.</summary>
public class BusinessException : Exception
{
    public BusinessException(string message, Exception? inner = null) : base(message, inner) { }
}

/// <summary>Lỗi kiểm tra dữ liệu đầu vào. Errors: tên thuộc tính -> thông báo, dùng để gắn vào ErrorProvider.</summary>
public class ValidationException : BusinessException
{
    public IReadOnlyDictionary<string, string> Errors { get; }

    public ValidationException(IDictionary<string, string> errors)
        : base(string.Join(Environment.NewLine, errors.Values))
    {
        Errors = new Dictionary<string, string>(errors);
    }

    public ValidationException(string field, string message)
        : this(new Dictionary<string, string> { [field] = message }) { }
}

/// <summary>Người dùng chưa đăng nhập hoặc không đủ quyền thực hiện thao tác.</summary>
public class PermissionDeniedException : BusinessException
{
    public PermissionDeniedException(string message = "Bạn không có quyền thực hiện thao tác này.")
        : base(message) { }
}

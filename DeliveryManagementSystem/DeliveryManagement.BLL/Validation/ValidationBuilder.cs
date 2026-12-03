using System.Net.Mail;
using DeliveryManagement.BLL.Exceptions;

namespace DeliveryManagement.BLL.Validation;

/// <summary>Gom nhiều lỗi kiểm tra rồi ném MỘT ValidationException để GUI hiển thị tất cả cùng lúc.</summary>
internal sealed class ValidationBuilder
{
    private readonly Dictionary<string, string> _errors = new();

    public bool IsValid => _errors.Count == 0;

    public ValidationBuilder Check(bool condition, string field, string message)
    {
        if (!condition && !_errors.ContainsKey(field))
            _errors[field] = message;
        return this;
    }

    public ValidationBuilder Required(string field, string? value, string label, int maxLength = 0)
    {
        if (string.IsNullOrWhiteSpace(value))
            return Check(false, field, $"{label} không được để trống.");

        return MaxLength(field, value, label, maxLength);
    }

    public ValidationBuilder MaxLength(string field, string? value, string label, int maxLength)
    {
        if (maxLength > 0 && value != null && value.Trim().Length > maxLength)
            Check(false, field, $"{label} tối đa {maxLength} ký tự.");
        return this;
    }

    public ValidationBuilder Phone(string field, string? value, string label, bool required = true)
    {
        if (string.IsNullOrWhiteSpace(value))
            return required ? Check(false, field, $"{label} không được để trống.") : this;

        return Check(PhoneHelper.IsValid(value), field, $"{label} không hợp lệ (ví dụ: 0901234567).");
    }

    public ValidationBuilder Email(string field, string? value, string label = "Email")
    {
        if (string.IsNullOrWhiteSpace(value)) return this;

        var ok = value.Trim().Length <= 100 && MailAddress.TryCreate(value.Trim(), out _);
        return Check(ok, field, $"{label} không hợp lệ.");
    }

    public void ThrowIfInvalid()
    {
        if (_errors.Count > 0) throw new ValidationException(_errors);
    }
}

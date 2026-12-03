using System.Security.Cryptography;
using System.Text;

namespace DeliveryManagement.BLL.Security;

/// <summary>
/// Băm mật khẩu: PasswordHash = SHA256( salt + password ) dạng HEX in hoa (khớp dữ liệu mẫu trong script SQL).
/// Mỗi tài khoản có salt ngẫu nhiên riêng (32 ký tự hex).
/// </summary>
public static class PasswordHasher
{
    public static string GenerateSalt() =>
        Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();

    public static string Hash(string password, string salt)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(salt + password));
        return Convert.ToHexString(bytes);   // HEX in hoa
    }

    /// <summary>So sánh theo thời gian hằng định để tránh timing attack.</summary>
    public static bool Verify(string password, string salt, string expectedHash)
    {
        var actual = Encoding.UTF8.GetBytes(Hash(password, salt));
        var expected = Encoding.UTF8.GetBytes((expectedHash ?? string.Empty).ToUpperInvariant());
        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }

    /// <summary>Trả về thông báo lỗi nếu mật khẩu yếu, hoặc null nếu hợp lệ.</summary>
    public static string? ValidateStrength(string? password)
    {
        if (string.IsNullOrEmpty(password) || password.Length < BusinessRules.MinPasswordLength)
            return $"Mật khẩu phải có ít nhất {BusinessRules.MinPasswordLength} ký tự.";

        if (!password.Any(char.IsLetter) || !password.Any(char.IsDigit))
            return "Mật khẩu phải gồm cả chữ và số.";

        return null;
    }
}

using System.Text.RegularExpressions;

namespace DeliveryManagement.BLL.Validation;

public static class PhoneHelper
{
    // Số Việt Nam: bắt đầu bằng 0, tổng 10-11 chữ số (di động, bàn).
    private static readonly Regex ValidPattern = new(@"^0\d{9,10}$", RegexOptions.Compiled);

    /// <summary>Bỏ khoảng trắng, dấu chấm, gạch...; đổi +84 / 84 đầu số thành 0.</summary>
    public static string Normalize(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return string.Empty;

        var s = new string(phone.Where(c => char.IsDigit(c) || c == '+').ToArray());

        if (s.StartsWith("+84")) s = "0" + s[3..];
        else if (s.StartsWith("84") && s.Length >= 11) s = "0" + s[2..];

        return s;
    }

    public static bool IsValid(string? phone) => ValidPattern.IsMatch(Normalize(phone));
}

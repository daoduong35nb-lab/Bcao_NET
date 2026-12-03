using System.Globalization;

namespace DeliveryManagement.GUI.Helpers;

internal static class UiFormat
{
    public static readonly CultureInfo Vi = new("vi-VN");

    public static string Money(decimal value) => value.ToString("N0", Vi) + " đ";

    public static string Number(int value) => value.ToString("N0", Vi);

    /// <summary>Rút gọn số tiền cho trục biểu đồ: 1,5 tr / 350K.</summary>
    public static string Compact(decimal value)
    {
        var abs = Math.Abs(value);
        if (abs >= 1_000_000_000m) return (value / 1_000_000_000m).ToString("0.##", Vi) + " tỷ";
        if (abs >= 1_000_000m) return (value / 1_000_000m).ToString("0.##", Vi) + " tr";
        if (abs >= 1_000m) return (value / 1_000m).ToString("0.#", Vi) + "K";
        return value.ToString("0", Vi);
    }
}

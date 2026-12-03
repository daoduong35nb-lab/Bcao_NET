using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL;

/// <summary>Hàm tiện ích đọc dữ liệu theo tên cột, tự xử lý NULL.</summary>
internal static class DataReaderExtensions
{
    public static int GetInt(this SqlDataReader r, string col) => r.GetInt32(r.GetOrdinal(col));

    public static int? GetIntOrNull(this SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }

    public static long GetLong(this SqlDataReader r, string col) => r.GetInt64(r.GetOrdinal(col));

    public static byte GetTiny(this SqlDataReader r, string col) => r.GetByte(r.GetOrdinal(col));

    public static byte? GetTinyOrNull(this SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? null : r.GetByte(i);
    }

    public static decimal GetDec(this SqlDataReader r, string col) => r.GetDecimal(r.GetOrdinal(col));

    public static string GetStr(this SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? string.Empty : r.GetString(i);
    }

    public static string? GetStrOrNull(this SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    public static bool GetBool(this SqlDataReader r, string col) => r.GetBoolean(r.GetOrdinal(col));

    public static DateTime GetDate(this SqlDataReader r, string col) => r.GetDateTime(r.GetOrdinal(col));

    public static DateTime? GetDateOrNull(this SqlDataReader r, string col)
    {
        var i = r.GetOrdinal(col);
        return r.IsDBNull(i) ? null : r.GetDateTime(i);
    }
}

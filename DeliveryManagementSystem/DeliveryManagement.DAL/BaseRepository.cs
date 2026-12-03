using System.Data;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL;

/// <summary>
/// Lớp cơ sở cho mọi Repository: cung cấp hàm truy vấn bất đồng bộ với tham số hóa (Parameterized Query)
/// và hàm chạy transaction. Mọi câu SQL đều truyền giá trị qua SqlParameter, KHÔNG nối chuỗi từ dữ liệu người dùng.
/// </summary>
public abstract class BaseRepository
{
    // ------------------------------------------------------------------
    // Tạo tham số
    // ------------------------------------------------------------------

    /// <summary>Tạo SqlParameter; null được đổi thành DBNull, enum được đổi sang kiểu số nền.</summary>
    protected static SqlParameter P(string name, object? value)
    {
        if (value is Enum)
            value = Convert.ChangeType(value, Enum.GetUnderlyingType(value.GetType()));

        return new SqlParameter(name, value ?? DBNull.Value);
    }

    /// <summary>Tham số ngày giờ có kiểu rõ ràng (tránh suy luận sai kiểu khi giá trị null).</summary>
    protected static SqlParameter PDate(string name, DateTime? value) =>
        new(name, SqlDbType.DateTime2) { Value = (object?)value ?? DBNull.Value };

    /// <summary>Escape ký tự đặc biệt của LIKE (% _ [) để tìm đúng chuỗi người dùng nhập.</summary>
    protected static string EscapeLike(string input) =>
        input.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");

    // ------------------------------------------------------------------
    // Hàm làm việc trên kết nối / transaction có sẵn (hậu tố Tx)
    // ------------------------------------------------------------------

    protected static SqlCommand BuildCommand(
        SqlConnection conn, SqlTransaction? tran, string sql, SqlParameter[] ps,
        CommandType type = CommandType.Text)
    {
        var cmd = conn.CreateCommand();
        cmd.CommandText = sql;
        cmd.CommandType = type;
        cmd.Transaction = tran;
        cmd.CommandTimeout = 30;
        if (ps.Length > 0) cmd.Parameters.AddRange(ps);
        return cmd;
    }

    protected static async Task<List<T>> QueryTxAsync<T>(
        SqlConnection conn, SqlTransaction? tran, string sql,
        Func<SqlDataReader, T> map, params SqlParameter[] ps)
    {
        await using var cmd = BuildCommand(conn, tran, sql, ps);
        await using var reader = await cmd.ExecuteReaderAsync();
        var list = new List<T>();
        while (await reader.ReadAsync())
            list.Add(map(reader));
        return list;
    }

    protected static async Task<T?> QuerySingleTxAsync<T>(
        SqlConnection conn, SqlTransaction? tran, string sql,
        Func<SqlDataReader, T> map, params SqlParameter[] ps)
    {
        var list = await QueryTxAsync(conn, tran, sql, map, ps);
        return list.Count == 0 ? default : list[0];
    }

    protected static async Task<int> ExecuteTxAsync(
        SqlConnection conn, SqlTransaction? tran, string sql, params SqlParameter[] ps)
    {
        await using var cmd = BuildCommand(conn, tran, sql, ps);
        return await cmd.ExecuteNonQueryAsync();
    }

    protected static async Task<object?> ScalarTxAsync(
        SqlConnection conn, SqlTransaction? tran, string sql, params SqlParameter[] ps)
    {
        await using var cmd = BuildCommand(conn, tran, sql, ps);
        var result = await cmd.ExecuteScalarAsync();
        return result == DBNull.Value ? null : result;
    }

    // ------------------------------------------------------------------
    // Hàm tự mở / đóng kết nối (dùng cho truy vấn đơn lẻ)
    // ------------------------------------------------------------------

    private static async Task<T> RunAsync<T>(Func<SqlConnection, Task<T>> action)
    {
        try
        {
            await using var conn = DbConnectionFactory.Create();
            await conn.OpenAsync();
            return await action(conn);
        }
        catch (SqlException ex)
        {
            throw DataAccessException.From(ex);
        }
    }

    protected Task<List<T>> QueryAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps) =>
        RunAsync(conn => QueryTxAsync(conn, null, sql, map, ps));

    protected Task<T?> QuerySingleAsync<T>(string sql, Func<SqlDataReader, T> map, params SqlParameter[] ps) =>
        RunAsync(conn => QuerySingleTxAsync(conn, null, sql, map, ps));

    protected Task<int> ExecuteAsync(string sql, params SqlParameter[] ps) =>
        RunAsync(conn => ExecuteTxAsync(conn, null, sql, ps));

    protected Task<object?> ScalarAsync(string sql, params SqlParameter[] ps) =>
        RunAsync(conn => ScalarTxAsync(conn, null, sql, ps));

    // ------------------------------------------------------------------
    // Transaction
    // ------------------------------------------------------------------

    /// <summary>Chạy một nhóm thao tác trong một transaction; lỗi thì tự Rollback.</summary>
    protected async Task<T> InTransactionAsync<T>(Func<SqlConnection, SqlTransaction, Task<T>> work)
    {
        try
        {
            await using var conn = DbConnectionFactory.Create();
            await conn.OpenAsync();
            await using var tran = (SqlTransaction)await conn.BeginTransactionAsync();
            try
            {
                var result = await work(conn, tran);
                await tran.CommitAsync();
                return result;
            }
            catch
            {
                await tran.RollbackAsync();
                throw;
            }
        }
        catch (SqlException ex)
        {
            throw DataAccessException.From(ex);
        }
    }
}

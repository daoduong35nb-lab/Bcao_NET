using System.Text;
using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

public class CustomerRepository : BaseRepository
{
    private const string SelectSql = @"
SELECT c.CustomerId, c.CustomerCode, c.FullName, c.Phone, c.Email, c.Address, c.Note, c.IsActive, c.CreatedAt,
       (SELECT COUNT(*) FROM dbo.Orders o WHERE o.SenderId = c.CustomerId) AS OrderCount,
       (SELECT MAX(o.CreatedAt) FROM dbo.Orders o WHERE o.SenderId = c.CustomerId) AS LastOrderAt
FROM dbo.Customers c ";

    private static Customer Map(SqlDataReader r) => new()
    {
        CustomerId = r.GetInt("CustomerId"),
        CustomerCode = r.GetStr("CustomerCode"),
        FullName = r.GetStr("FullName"),
        Phone = r.GetStr("Phone"),
        Email = r.GetStrOrNull("Email"),
        Address = r.GetStr("Address"),
        Note = r.GetStrOrNull("Note"),
        IsActive = r.GetBool("IsActive"),
        CreatedAt = r.GetDate("CreatedAt"),
        OrderCount = r.GetInt("OrderCount"),
        LastOrderAt = r.GetDateOrNull("LastOrderAt")
    };

    public Task<List<Customer>> GetAllAsync(string? keyword = null, bool includeInactive = false)
    {
        var sql = new StringBuilder(SelectSql).Append("WHERE 1 = 1 ");
        var ps = new List<SqlParameter>();

        if (!includeInactive) sql.Append("AND c.IsActive = 1 ");

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql.Append("AND (c.FullName LIKE @K OR c.Phone LIKE @K OR c.CustomerCode LIKE @K) ");
            ps.Add(P("@K", "%" + EscapeLike(keyword.Trim()) + "%"));
        }

        sql.Append("ORDER BY c.FullName");
        return QueryAsync<Customer>(sql.ToString(), Map, ps.ToArray());
    }

    /// <summary>Tìm nhanh khi tạo đơn: gõ SĐT / tên / mã để gợi ý, mặc định tối đa 10 kết quả.</summary>
    public Task<List<Customer>> SearchQuickAsync(string keyword, int top = 10) =>
        QueryAsync<Customer>(
            SelectSql.Replace("SELECT c.CustomerId", "SELECT TOP (@Top) c.CustomerId") +
            @"WHERE c.IsActive = 1 AND (c.Phone LIKE @K OR c.FullName LIKE @K OR c.CustomerCode LIKE @K)
              ORDER BY c.FullName",
            Map, P("@Top", top), P("@K", "%" + EscapeLike(keyword.Trim()) + "%"));

    public Task<Customer?> GetByIdAsync(int customerId) =>
        QuerySingleAsync<Customer>(SelectSql + "WHERE c.CustomerId = @Id", Map, P("@Id", customerId));

    public Task<Customer?> GetByPhoneAsync(string phone) =>
        QuerySingleAsync<Customer>(SelectSql + "WHERE c.Phone = @Phone AND c.IsActive = 1", Map, P("@Phone", phone));

    /// <summary>
    /// Thêm khách hàng; mã KHxxxx được sinh ngay trong câu lệnh INSERT (có khóa UPDLOCK nên không trùng mã).
    /// </summary>
    public async Task<Customer> InsertAsync(Customer c)
    {
        var rows = await QueryAsync<(int Id, string Code)>(
            @"INSERT INTO dbo.Customers (CustomerCode, FullName, Phone, Email, Address, Note, IsActive)
              OUTPUT INSERTED.CustomerId, INSERTED.CustomerCode
              SELECT N'KH' + RIGHT(N'0000' + CAST(ISNULL(MAX(TRY_CAST(SUBSTRING(CustomerCode, 3, 10) AS INT)), 0) + 1 AS NVARCHAR(10)), 4),
                     @FullName, @Phone, @Email, @Address, @Note, @IsActive
              FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)",
            r => (r.GetInt("CustomerId"), r.GetStr("CustomerCode")),
            P("@FullName", c.FullName), P("@Phone", c.Phone), P("@Email", c.Email),
            P("@Address", c.Address), P("@Note", c.Note), P("@IsActive", c.IsActive));

        c.CustomerId = rows[0].Id;
        c.CustomerCode = rows[0].Code;
        return c;
    }

    public async Task<bool> UpdateAsync(Customer c) =>
        await ExecuteAsync(
            @"UPDATE dbo.Customers
              SET FullName = @FullName, Phone = @Phone, Email = @Email, Address = @Address, Note = @Note
              WHERE CustomerId = @Id",
            P("@FullName", c.FullName), P("@Phone", c.Phone), P("@Email", c.Email),
            P("@Address", c.Address), P("@Note", c.Note), P("@Id", c.CustomerId)) > 0;

    /// <summary>Ngừng / kích hoạt khách hàng (xóa mềm để giữ lịch sử đơn).</summary>
    public async Task<bool> SetActiveAsync(int customerId, bool isActive) =>
        await ExecuteAsync("UPDATE dbo.Customers SET IsActive = @Active WHERE CustomerId = @Id",
            P("@Active", isActive), P("@Id", customerId)) > 0;
}

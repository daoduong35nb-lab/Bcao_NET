using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

public class UserRepository : BaseRepository
{
    private const string SelectSql = @"
SELECT u.UserId, u.Username, u.PasswordHash, u.PasswordSalt, u.FullName, u.Email, u.Phone,
       u.RoleId, u.IsActive, u.CreatedAt, u.LastLoginAt, d.DriverId
FROM dbo.Users u
LEFT JOIN dbo.Drivers d ON d.UserId = u.UserId ";

    private static User Map(SqlDataReader r) => new()
    {
        UserId = r.GetInt("UserId"),
        Username = r.GetStr("Username"),
        PasswordHash = r.GetStr("PasswordHash"),
        PasswordSalt = r.GetStr("PasswordSalt"),
        FullName = r.GetStr("FullName"),
        Email = r.GetStrOrNull("Email"),
        Phone = r.GetStrOrNull("Phone"),
        Role = (UserRole)r.GetInt("RoleId"),
        IsActive = r.GetBool("IsActive"),
        CreatedAt = r.GetDate("CreatedAt"),
        LastLoginAt = r.GetDateOrNull("LastLoginAt"),
        DriverId = r.GetIntOrNull("DriverId")
    };

    public Task<User?> GetByUsernameAsync(string username) =>
        QuerySingleAsync<User>(SelectSql + "WHERE u.Username = @Username", Map, P("@Username", username));

    public Task<User?> GetByIdAsync(int userId) =>
        QuerySingleAsync<User>(SelectSql + "WHERE u.UserId = @Id", Map, P("@Id", userId));

    public Task<List<User>> GetAllAsync(string? keyword = null)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return QueryAsync<User>(SelectSql + "ORDER BY u.UserId", Map);

        var like = "%" + EscapeLike(keyword.Trim()) + "%";
        return QueryAsync<User>(
            SelectSql + "WHERE u.Username LIKE @K OR u.FullName LIKE @K ORDER BY u.UserId",
            Map, P("@K", like));
    }

    /// <summary>Thêm tài khoản (BLL đã băm mật khẩu). Trả về UserId mới.</summary>
    public async Task<int> InsertAsync(User user)
    {
        var id = await ScalarAsync(
            @"INSERT INTO dbo.Users (Username, PasswordHash, PasswordSalt, FullName, Email, Phone, RoleId, IsActive)
              OUTPUT INSERTED.UserId
              VALUES (@Username, @Hash, @Salt, @FullName, @Email, @Phone, @RoleId, @IsActive)",
            P("@Username", user.Username), P("@Hash", user.PasswordHash), P("@Salt", user.PasswordSalt),
            P("@FullName", user.FullName), P("@Email", user.Email), P("@Phone", user.Phone),
            P("@RoleId", (int)user.Role), P("@IsActive", user.IsActive));

        user.UserId = Convert.ToInt32(id);
        return user.UserId;
    }

    public async Task<bool> UpdateAsync(User user) =>
        await ExecuteAsync(
            @"UPDATE dbo.Users
              SET FullName = @FullName, Email = @Email, Phone = @Phone, RoleId = @RoleId, IsActive = @IsActive
              WHERE UserId = @Id",
            P("@FullName", user.FullName), P("@Email", user.Email), P("@Phone", user.Phone),
            P("@RoleId", (int)user.Role), P("@IsActive", user.IsActive), P("@Id", user.UserId)) > 0;

    public async Task<bool> UpdatePasswordAsync(int userId, string hash, string salt) =>
        await ExecuteAsync(
            "UPDATE dbo.Users SET PasswordHash = @Hash, PasswordSalt = @Salt WHERE UserId = @Id",
            P("@Hash", hash), P("@Salt", salt), P("@Id", userId)) > 0;

    public Task<int> UpdateLastLoginAsync(int userId) =>
        ExecuteAsync("UPDATE dbo.Users SET LastLoginAt = SYSDATETIME() WHERE UserId = @Id", P("@Id", userId));

    public async Task<bool> SetActiveAsync(int userId, bool isActive) =>
        await ExecuteAsync("UPDATE dbo.Users SET IsActive = @Active WHERE UserId = @Id",
            P("@Active", isActive), P("@Id", userId)) > 0;

    public async Task<bool> UsernameExistsAsync(string username, int? excludeUserId = null)
    {
        var count = await ScalarAsync(
            "SELECT COUNT(1) FROM dbo.Users WHERE Username = @Username AND (@Exclude IS NULL OR UserId <> @Exclude)",
            P("@Username", username), P("@Exclude", excludeUserId));
        return Convert.ToInt32(count) > 0;
    }
}

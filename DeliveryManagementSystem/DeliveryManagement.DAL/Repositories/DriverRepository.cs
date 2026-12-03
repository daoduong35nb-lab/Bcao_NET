using System.Text;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

public class DriverRepository : BaseRepository
{
    private const string SelectSql = @"
SELECT d.DriverId, d.DriverCode, d.UserId, u.Username, d.FullName, d.Phone, d.IdCardNumber,
       d.LicensePlate, d.VehicleType, d.ZoneId, z.ZoneName, d.Status, d.IsActive, d.CreatedAt,
       (SELECT COUNT(*) FROM dbo.Orders o WHERE o.DriverId = d.DriverId AND o.StatusId IN (1, 2, 3)) AS ActiveOrderCount
FROM dbo.Drivers d
LEFT JOIN dbo.Zones z ON z.ZoneId = d.ZoneId
LEFT JOIN dbo.Users u ON u.UserId = d.UserId ";

    private static Driver Map(SqlDataReader r) => new()
    {
        DriverId = r.GetInt("DriverId"),
        DriverCode = r.GetStr("DriverCode"),
        UserId = r.GetIntOrNull("UserId"),
        Username = r.GetStrOrNull("Username"),
        FullName = r.GetStr("FullName"),
        Phone = r.GetStr("Phone"),
        IdCardNumber = r.GetStrOrNull("IdCardNumber"),
        LicensePlate = r.GetStr("LicensePlate"),
        VehicleType = r.GetStrOrNull("VehicleType"),
        ZoneId = r.GetIntOrNull("ZoneId"),
        ZoneName = r.GetStrOrNull("ZoneName"),
        Status = (DriverStatus)r.GetTiny("Status"),
        IsActive = r.GetBool("IsActive"),
        CreatedAt = r.GetDate("CreatedAt"),
        ActiveOrderCount = r.GetInt("ActiveOrderCount")
    };

    public Task<List<Driver>> GetAllAsync(string? keyword = null, DriverStatus? status = null, bool includeInactive = false)
    {
        var sql = new StringBuilder(SelectSql).Append("WHERE 1 = 1 ");
        var ps = new List<SqlParameter>();

        if (!includeInactive) sql.Append("AND d.IsActive = 1 ");

        if (status.HasValue)
        {
            sql.Append("AND d.Status = @Status ");
            ps.Add(P("@Status", status.Value));
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            sql.Append("AND (d.FullName LIKE @K OR d.Phone LIKE @K OR d.LicensePlate LIKE @K OR d.DriverCode LIKE @K) ");
            ps.Add(P("@K", "%" + EscapeLike(keyword.Trim()) + "%"));
        }

        sql.Append("ORDER BY d.DriverCode");
        return QueryAsync<Driver>(sql.ToString(), Map, ps.ToArray());
    }

    /// <summary>
    /// Danh sách tài xế có thể nhận đơn (đang hoạt động, không nghỉ). onlyReady = true: chỉ lấy tài xế "Sẵn sàng".
    /// Nếu truyền zoneId, tài xế phụ trách khu vực đó được xếp lên trước, sau đó ưu tiên người ít đơn nhất.
    /// </summary>
    public Task<List<Driver>> GetAvailableAsync(int? zoneId = null, bool onlyReady = false)
    {
        var sql = new StringBuilder(SelectSql).Append("WHERE d.IsActive = 1 AND d.Status <> 2 ");
        var ps = new List<SqlParameter>();

        if (onlyReady) sql.Append("AND d.Status = 0 ");

        if (zoneId.HasValue)
        {
            sql.Append("ORDER BY CASE WHEN d.ZoneId = @ZoneId THEN 0 ELSE 1 END, ActiveOrderCount, d.DriverCode");
            ps.Add(P("@ZoneId", zoneId.Value));
        }
        else
        {
            sql.Append("ORDER BY ActiveOrderCount, d.DriverCode");
        }

        return QueryAsync<Driver>(sql.ToString(), Map, ps.ToArray());
    }

    public Task<Driver?> GetByIdAsync(int driverId) =>
        QuerySingleAsync<Driver>(SelectSql + "WHERE d.DriverId = @Id", Map, P("@Id", driverId));

    public Task<Driver?> GetByUserIdAsync(int userId) =>
        QuerySingleAsync<Driver>(SelectSql + "WHERE d.UserId = @UserId", Map, P("@UserId", userId));

    /// <summary>Thêm tài xế; mã TXxxx được sinh trong câu lệnh INSERT.</summary>
    public async Task<Driver> InsertAsync(Driver d)
    {
        var rows = await QueryAsync<(int Id, string Code)>(
            @"INSERT INTO dbo.Drivers (DriverCode, UserId, FullName, Phone, IdCardNumber, LicensePlate, VehicleType, ZoneId, Status, IsActive)
              OUTPUT INSERTED.DriverId, INSERTED.DriverCode
              SELECT N'TX' + RIGHT(N'000' + CAST(ISNULL(MAX(TRY_CAST(SUBSTRING(DriverCode, 3, 10) AS INT)), 0) + 1 AS NVARCHAR(10)), 3),
                     @UserId, @FullName, @Phone, @IdCard, @Plate, @Vehicle, @ZoneId, @Status, @IsActive
              FROM dbo.Drivers WITH (UPDLOCK, HOLDLOCK)",
            r => (r.GetInt("DriverId"), r.GetStr("DriverCode")),
            P("@UserId", d.UserId), P("@FullName", d.FullName), P("@Phone", d.Phone),
            P("@IdCard", d.IdCardNumber), P("@Plate", d.LicensePlate), P("@Vehicle", d.VehicleType),
            P("@ZoneId", d.ZoneId), P("@Status", d.Status), P("@IsActive", d.IsActive));

        d.DriverId = rows[0].Id;
        d.DriverCode = rows[0].Code;
        return d;
    }

    public async Task<bool> UpdateAsync(Driver d) =>
        await ExecuteAsync(
            @"UPDATE dbo.Drivers
              SET UserId = @UserId, FullName = @FullName, Phone = @Phone, IdCardNumber = @IdCard,
                  LicensePlate = @Plate, VehicleType = @Vehicle, ZoneId = @ZoneId
              WHERE DriverId = @Id",
            P("@UserId", d.UserId), P("@FullName", d.FullName), P("@Phone", d.Phone),
            P("@IdCard", d.IdCardNumber), P("@Plate", d.LicensePlate), P("@Vehicle", d.VehicleType),
            P("@ZoneId", d.ZoneId), P("@Id", d.DriverId)) > 0;

    public async Task<bool> UpdateStatusAsync(int driverId, DriverStatus status) =>
        await ExecuteAsync("UPDATE dbo.Drivers SET Status = @Status WHERE DriverId = @Id",
            P("@Status", status), P("@Id", driverId)) > 0;

    public async Task<bool> SetActiveAsync(int driverId, bool isActive) =>
        await ExecuteAsync("UPDATE dbo.Drivers SET IsActive = @Active WHERE DriverId = @Id",
            P("@Active", isActive), P("@Id", driverId)) > 0;
}

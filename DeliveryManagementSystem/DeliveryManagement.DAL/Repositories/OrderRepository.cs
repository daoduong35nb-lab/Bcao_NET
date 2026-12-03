using System.Data;
using System.Text;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

public class OrderRepository : BaseRepository
{
    private const string SelectSql = @"
SELECT o.OrderId, o.TrackingCode, o.SenderId, o.SenderName, o.SenderPhone, o.SenderAddress,
       o.ReceiverName, o.ReceiverPhone, o.ReceiverAddress, o.ZoneId, o.GoodsTypeId,
       o.WeightKg, o.ShippingFee, o.CodAmount, o.Note, o.StatusId, o.DriverId, o.FailReason,
       o.CreatedBy, o.CreatedAt, o.UpdatedAt, o.DeliveredAt,
       z.ZoneName, g.Name AS GoodsTypeName, d.FullName AS DriverName, d.LicensePlate AS DriverPlate,
       u.FullName AS CreatedByName
FROM dbo.Orders o
JOIN dbo.Zones z      ON z.ZoneId = o.ZoneId
JOIN dbo.GoodsTypes g ON g.GoodsTypeId = o.GoodsTypeId
JOIN dbo.Users u      ON u.UserId = o.CreatedBy
LEFT JOIN dbo.Drivers d ON d.DriverId = o.DriverId ";

    private const string CountSql = "SELECT COUNT(*) FROM dbo.Orders o ";

    private static Order Map(SqlDataReader r) => new()
    {
        OrderId = r.GetInt("OrderId"),
        TrackingCode = r.GetStr("TrackingCode"),
        SenderId = r.GetIntOrNull("SenderId"),
        SenderName = r.GetStr("SenderName"),
        SenderPhone = r.GetStr("SenderPhone"),
        SenderAddress = r.GetStr("SenderAddress"),
        ReceiverName = r.GetStr("ReceiverName"),
        ReceiverPhone = r.GetStr("ReceiverPhone"),
        ReceiverAddress = r.GetStr("ReceiverAddress"),
        ZoneId = r.GetInt("ZoneId"),
        GoodsTypeId = r.GetInt("GoodsTypeId"),
        WeightKg = r.GetDec("WeightKg"),
        ShippingFee = r.GetDec("ShippingFee"),
        CodAmount = r.GetDec("CodAmount"),
        Note = r.GetStrOrNull("Note"),
        Status = (OrderStatus)r.GetTiny("StatusId"),
        DriverId = r.GetIntOrNull("DriverId"),
        FailReason = r.GetStrOrNull("FailReason"),
        CreatedBy = r.GetInt("CreatedBy"),
        CreatedAt = r.GetDate("CreatedAt"),
        UpdatedAt = r.GetDateOrNull("UpdatedAt"),
        DeliveredAt = r.GetDateOrNull("DeliveredAt"),
        ZoneName = r.GetStr("ZoneName"),
        GoodsTypeName = r.GetStr("GoodsTypeName"),
        DriverName = r.GetStrOrNull("DriverName"),
        DriverPlate = r.GetStrOrNull("DriverPlate"),
        CreatedByName = r.GetStr("CreatedByName")
    };

    // ------------------------------------------------------------------
    // Truy vấn
    // ------------------------------------------------------------------

    public Task<Order?> GetByIdAsync(int orderId) =>
        QuerySingleAsync<Order>(SelectSql + "WHERE o.OrderId = @Id", Map, P("@Id", orderId));

    public Task<Order?> GetByTrackingCodeAsync(string trackingCode) =>
        QuerySingleAsync<Order>(SelectSql + "WHERE o.TrackingCode = @Code", Map, P("@Code", trackingCode.Trim()));

    /// <summary>Tìm kiếm / lọc đa điều kiện (mã đơn, SĐT, trạng thái, khoảng ngày, tài xế...) có hỗ trợ phân trang.</summary>
    public Task<List<Order>> SearchAsync(OrderSearchFilter filter)
    {
        var (where, ps) = BuildWhere(filter);
        var sql = new StringBuilder(SelectSql).Append(where).Append(" ORDER BY o.CreatedAt DESC, o.OrderId DESC");

        if (filter.PageSize > 0)
        {
            sql.Append(" OFFSET @Skip ROWS FETCH NEXT @Take ROWS ONLY");
            ps.Add(P("@Skip", (Math.Max(filter.PageIndex, 1) - 1) * filter.PageSize));
            ps.Add(P("@Take", filter.PageSize));
        }

        return QueryAsync<Order>(sql.ToString(), Map, ps.ToArray());
    }

    /// <summary>Tổng số đơn khớp điều kiện (bỏ qua phân trang) - dùng để tính số trang.</summary>
    public async Task<int> CountAsync(OrderSearchFilter filter)
    {
        var (where, ps) = BuildWhere(filter);
        var count = await ScalarAsync(CountSql + where, ps.ToArray());
        return Convert.ToInt32(count);
    }

    private static (string Where, List<SqlParameter> Params) BuildWhere(OrderSearchFilter f)
    {
        var sb = new StringBuilder("WHERE 1 = 1 ");
        var ps = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(f.TrackingCode))
        {
            sb.Append("AND o.TrackingCode LIKE @Code ");
            ps.Add(P("@Code", "%" + EscapeLike(f.TrackingCode.Trim()) + "%"));
        }

        if (!string.IsNullOrWhiteSpace(f.Phone))
        {
            sb.Append("AND (o.SenderPhone LIKE @Phone OR o.ReceiverPhone LIKE @Phone) ");
            ps.Add(P("@Phone", "%" + EscapeLike(f.Phone.Trim()) + "%"));
        }

        if (f.Status.HasValue)
        {
            sb.Append("AND o.StatusId = @Status ");
            ps.Add(P("@Status", f.Status.Value));
        }

        if (f.OnlyActive)
            sb.Append("AND o.StatusId IN (1, 2, 3) ");

        if (f.FromDate.HasValue)
        {
            sb.Append("AND o.CreatedAt >= @From ");
            ps.Add(PDate("@From", f.FromDate.Value.Date));
        }

        if (f.ToDate.HasValue)
        {
            sb.Append("AND o.CreatedAt < @To ");
            ps.Add(PDate("@To", f.ToDate.Value.Date.AddDays(1)));
        }

        if (f.DriverId.HasValue)
        {
            sb.Append("AND o.DriverId = @DriverId ");
            ps.Add(P("@DriverId", f.DriverId.Value));
        }

        if (f.SenderId.HasValue)
        {
            sb.Append("AND o.SenderId = @SenderId ");
            ps.Add(P("@SenderId", f.SenderId.Value));
        }

        return (sb.ToString(), ps);
    }

    // ------------------------------------------------------------------
    // Tạo / sửa đơn
    // ------------------------------------------------------------------

    /// <summary>
    /// Tạo đơn mới trong MỘT transaction: sinh mã vận đơn (sp_GenerateTrackingCode) + INSERT đơn
    /// + ghi dòng lịch sử đầu tiên (Tạo mới -> Chờ xác nhận). Trả về chính đối tượng đã điền OrderId, TrackingCode, CreatedAt.
    /// </summary>
    public Task<Order> CreateAsync(Order order) =>
        InTransactionAsync(async (conn, tran) =>
        {
            // 1. Sinh mã vận đơn DHyyyyMMdd-NNN (ngày lấy theo đồng hồ của SQL Server)
            await using (var cmd = BuildCommand(conn, tran, "dbo.sp_GenerateTrackingCode",
                new[]
                {
                    new SqlParameter("@OrderDate", SqlDbType.Date) { Value = DBNull.Value },
                    new SqlParameter("@TrackingCode", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output }
                },
                CommandType.StoredProcedure))
            {
                await cmd.ExecuteNonQueryAsync();
                order.TrackingCode = (string)cmd.Parameters["@TrackingCode"].Value;
            }

            // 2. Thêm đơn hàng (đơn mới luôn ở trạng thái Chờ xác nhận, chưa có tài xế)
            var created = await QueryTxAsync<(int Id, DateTime CreatedAt)>(conn, tran,
                @"INSERT INTO dbo.Orders
                    (TrackingCode, SenderId, SenderName, SenderPhone, SenderAddress,
                     ReceiverName, ReceiverPhone, ReceiverAddress, ZoneId, GoodsTypeId,
                     WeightKg, ShippingFee, CodAmount, Note, StatusId, DriverId, CreatedBy)
                  OUTPUT INSERTED.OrderId, INSERTED.CreatedAt
                  VALUES
                    (@Code, @SenderId, @SenderName, @SenderPhone, @SenderAddress,
                     @ReceiverName, @ReceiverPhone, @ReceiverAddress, @ZoneId, @GoodsTypeId,
                     @Weight, @Fee, @Cod, @Note, 0, NULL, @CreatedBy)",
                r => (r.GetInt("OrderId"), r.GetDate("CreatedAt")),
                P("@Code", order.TrackingCode), P("@SenderId", order.SenderId),
                P("@SenderName", order.SenderName), P("@SenderPhone", order.SenderPhone),
                P("@SenderAddress", order.SenderAddress), P("@ReceiverName", order.ReceiverName),
                P("@ReceiverPhone", order.ReceiverPhone), P("@ReceiverAddress", order.ReceiverAddress),
                P("@ZoneId", order.ZoneId), P("@GoodsTypeId", order.GoodsTypeId),
                P("@Weight", order.WeightKg), P("@Fee", order.ShippingFee), P("@Cod", order.CodAmount),
                P("@Note", order.Note), P("@CreatedBy", order.CreatedBy));

            order.OrderId = created[0].Id;
            order.CreatedAt = created[0].CreatedAt;
            order.Status = OrderStatus.Pending;
            order.DriverId = null;

            // 3. Lịch sử
            await TrackingRepository.InsertTxAsync(conn, tran, order.OrderId, null,
                OrderStatus.Pending, "Tạo đơn hàng", order.CreatedBy);

            return order;
        });

    /// <summary>
    /// Sửa thông tin đơn. Chỉ cho phép khi đơn còn ở trạng thái Chờ xác nhận hoặc Đã gán tài xế.
    /// Trả về false nếu đơn không tồn tại hoặc đã qua giai đoạn được phép sửa.
    /// </summary>
    public async Task<bool> UpdateAsync(Order o) =>
        await ExecuteAsync(
            @"UPDATE dbo.Orders
              SET SenderId = @SenderId, SenderName = @SenderName, SenderPhone = @SenderPhone, SenderAddress = @SenderAddress,
                  ReceiverName = @ReceiverName, ReceiverPhone = @ReceiverPhone, ReceiverAddress = @ReceiverAddress,
                  ZoneId = @ZoneId, GoodsTypeId = @GoodsTypeId, WeightKg = @Weight,
                  ShippingFee = @Fee, CodAmount = @Cod, Note = @Note, UpdatedAt = SYSDATETIME()
              WHERE OrderId = @Id AND StatusId IN (0, 1)",
            P("@SenderId", o.SenderId), P("@SenderName", o.SenderName), P("@SenderPhone", o.SenderPhone),
            P("@SenderAddress", o.SenderAddress), P("@ReceiverName", o.ReceiverName),
            P("@ReceiverPhone", o.ReceiverPhone), P("@ReceiverAddress", o.ReceiverAddress),
            P("@ZoneId", o.ZoneId), P("@GoodsTypeId", o.GoodsTypeId), P("@Weight", o.WeightKg),
            P("@Fee", o.ShippingFee), P("@Cod", o.CodAmount), P("@Note", o.Note), P("@Id", o.OrderId)) > 0;

    // ------------------------------------------------------------------
    // Đổi trạng thái (nguyên tử)
    // ------------------------------------------------------------------

    /// <summary>
    /// Đổi trạng thái đơn trong một transaction:
    ///  1) khóa dòng đơn (UPDLOCK) và so sánh trạng thái hiện tại với ExpectedOldStatus (chống ghi đè đồng thời);
    ///  2) cập nhật đơn (trạng thái, tài xế, lý do, thời điểm giao);
    ///  3) ghi lịch sử hành trình;
    ///  4) nếu Giao thành công và có COD -> tạo bản ghi CodCollections (chưa nộp);
    ///  5) đồng bộ trạng thái tài xế (Sẵn sàng / Đang giao) của tài xế cũ và mới.
    /// </summary>
    public Task<StatusChangeResult> ChangeStatusAsync(OrderStatusChange change) =>
        InTransactionAsync(async (conn, tran) =>
        {
            var current = await QuerySingleTxAsync(conn, tran,
                "SELECT StatusId, DriverId FROM dbo.Orders WITH (UPDLOCK, ROWLOCK) WHERE OrderId = @Id",
                r => new { Status = (OrderStatus)r.GetTiny("StatusId"), DriverId = r.GetIntOrNull("DriverId") },
                P("@Id", change.OrderId));

            if (current is null) return StatusChangeResult.NotFound;
            if (current.Status != change.ExpectedOldStatus) return StatusChangeResult.Conflict;

            await ExecuteTxAsync(conn, tran,
                @"UPDATE dbo.Orders
                  SET StatusId = @New,
                      DriverId = COALESCE(@DriverId, DriverId),
                      FailReason = COALESCE(@FailReason, FailReason),
                      UpdatedAt = SYSDATETIME(),
                      DeliveredAt = CASE WHEN @New = 4 THEN SYSDATETIME() ELSE DeliveredAt END
                  WHERE OrderId = @Id",
                P("@New", change.NewStatus), P("@DriverId", change.DriverId),
                P("@FailReason", change.FailReason), P("@Id", change.OrderId));

            await TrackingRepository.InsertTxAsync(conn, tran, change.OrderId,
                change.ExpectedOldStatus, change.NewStatus, change.Note, change.ChangedBy);

            if (change.NewStatus == OrderStatus.Delivered)
            {
                await ExecuteTxAsync(conn, tran,
                    @"INSERT INTO dbo.CodCollections (OrderId, DriverId, Amount, CollectedAt, Status)
                      SELECT o.OrderId, o.DriverId, o.CodAmount, SYSDATETIME(), 0
                      FROM dbo.Orders o
                      WHERE o.OrderId = @Id AND o.CodAmount > 0 AND o.DriverId IS NOT NULL
                        AND NOT EXISTS (SELECT 1 FROM dbo.CodCollections c WHERE c.OrderId = o.OrderId)",
                    P("@Id", change.OrderId));
            }

            // Đồng bộ trạng thái tài xế cũ (nếu bị đổi) và tài xế hiện tại
            var driverIds = new[] { current.DriverId, change.DriverId }
                .Where(id => id.HasValue).Select(id => id!.Value).Distinct();

            foreach (var driverId in driverIds)
            {
                await ExecuteTxAsync(conn, tran,
                    @"UPDATE dbo.Drivers
                      SET Status = CASE WHEN EXISTS (SELECT 1 FROM dbo.Orders
                                                     WHERE DriverId = @DriverId AND StatusId IN (2, 3))
                                        THEN 1 ELSE 0 END
                      WHERE DriverId = @DriverId AND Status <> 2",
                    P("@DriverId", driverId));
            }

            return StatusChangeResult.Success;
        });
}

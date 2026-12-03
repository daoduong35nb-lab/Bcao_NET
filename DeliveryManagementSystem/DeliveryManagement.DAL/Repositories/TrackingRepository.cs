using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Lịch sử hành trình (OrderTrackingHistory) của đơn hàng.</summary>
public class TrackingRepository : BaseRepository
{
    private static OrderTrackingHistory Map(SqlDataReader r)
    {
        var oldStatus = r.GetTinyOrNull("OldStatusId");
        return new OrderTrackingHistory
        {
            HistoryId = r.GetLong("HistoryId"),
            OrderId = r.GetInt("OrderId"),
            OldStatus = oldStatus.HasValue ? (OrderStatus)oldStatus.Value : null,
            NewStatus = (OrderStatus)r.GetTiny("NewStatusId"),
            Note = r.GetStrOrNull("Note"),
            ChangedBy = r.GetInt("ChangedBy"),
            ChangedByName = r.GetStr("ChangedByName"),
            ChangedAt = r.GetDate("ChangedAt")
        };
    }

    /// <summary>Toàn bộ hành trình của một đơn, từ cũ đến mới.</summary>
    public Task<List<OrderTrackingHistory>> GetByOrderIdAsync(int orderId) =>
        QueryAsync<OrderTrackingHistory>(
            @"SELECT h.HistoryId, h.OrderId, h.OldStatusId, h.NewStatusId, h.Note,
                     h.ChangedBy, u.FullName AS ChangedByName, h.ChangedAt
              FROM dbo.OrderTrackingHistory h
              JOIN dbo.Users u ON u.UserId = h.ChangedBy
              WHERE h.OrderId = @OrderId
              ORDER BY h.ChangedAt, h.HistoryId",
            Map, P("@OrderId", orderId));

    /// <summary>Ghi một dòng lịch sử trong transaction đang mở (OrderRepository gọi hàm này).</summary>
    internal static Task<int> InsertTxAsync(
        SqlConnection conn, SqlTransaction tran, int orderId,
        OrderStatus? oldStatus, OrderStatus newStatus, string? note, int changedBy) =>
        ExecuteTxAsync(conn, tran,
            @"INSERT INTO dbo.OrderTrackingHistory (OrderId, OldStatusId, NewStatusId, Note, ChangedBy)
              VALUES (@OrderId, @Old, @New, @Note, @By)",
            P("@OrderId", orderId), P("@Old", oldStatus), P("@New", newStatus),
            P("@Note", note), P("@By", changedBy));
}

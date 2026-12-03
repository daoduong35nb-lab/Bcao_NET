using System.Text;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.DTO.Reports;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Đối soát tiền thu hộ (COD) giữa tài xế và công ty.</summary>
public class CodRepository : BaseRepository
{
    private const string SelectSql = @"
SELECT c.CodId, c.OrderId, o.TrackingCode, o.ReceiverName, c.DriverId, d.FullName AS DriverName,
       c.Amount, c.CollectedAt, c.Status, c.SubmittedAt, c.ConfirmedBy, u.FullName AS ConfirmedByName, c.Note
FROM dbo.CodCollections c
JOIN dbo.Orders o  ON o.OrderId = c.OrderId
JOIN dbo.Drivers d ON d.DriverId = c.DriverId
LEFT JOIN dbo.Users u ON u.UserId = c.ConfirmedBy ";

    private static CodCollection Map(SqlDataReader r) => new()
    {
        CodId = r.GetInt("CodId"),
        OrderId = r.GetInt("OrderId"),
        TrackingCode = r.GetStr("TrackingCode"),
        ReceiverName = r.GetStr("ReceiverName"),
        DriverId = r.GetInt("DriverId"),
        DriverName = r.GetStr("DriverName"),
        Amount = r.GetDec("Amount"),
        CollectedAt = r.GetDate("CollectedAt"),
        Status = (CodStatus)r.GetTiny("Status"),
        SubmittedAt = r.GetDateOrNull("SubmittedAt"),
        ConfirmedBy = r.GetIntOrNull("ConfirmedBy"),
        ConfirmedByName = r.GetStrOrNull("ConfirmedByName"),
        Note = r.GetStrOrNull("Note")
    };

    /// <summary>Danh sách khoản COD, lọc theo tài xế / trạng thái nộp / khoảng ngày thu.</summary>
    public Task<List<CodCollection>> GetAsync(int? driverId = null, CodStatus? status = null,
        DateTime? fromDate = null, DateTime? toDate = null)
    {
        var sql = new StringBuilder(SelectSql).Append("WHERE 1 = 1 ");
        var ps = new List<SqlParameter>();

        if (driverId.HasValue)
        {
            sql.Append("AND c.DriverId = @DriverId ");
            ps.Add(P("@DriverId", driverId.Value));
        }

        if (status.HasValue)
        {
            sql.Append("AND c.Status = @Status ");
            ps.Add(P("@Status", status.Value));
        }

        if (fromDate.HasValue)
        {
            sql.Append("AND c.CollectedAt >= @From ");
            ps.Add(PDate("@From", fromDate.Value.Date));
        }

        if (toDate.HasValue)
        {
            sql.Append("AND c.CollectedAt < @To ");
            ps.Add(PDate("@To", toDate.Value.Date.AddDays(1)));
        }

        sql.Append("ORDER BY c.CollectedAt DESC, c.CodId DESC");
        return QueryAsync<CodCollection>(sql.ToString(), Map, ps.ToArray());
    }

    /// <summary>Tổng hợp theo tài xế: đã thu / đã nộp / đang giữ. Tài xế chưa có COD vẫn hiện với số 0.</summary>
    public Task<List<CodSummaryRow>> GetSummaryByDriverAsync(DateTime? fromDate = null, DateTime? toDate = null) =>
        QueryAsync<CodSummaryRow>(
            @"SELECT d.DriverId, d.DriverCode, d.FullName, d.LicensePlate,
                     COUNT(c.CodId) AS OrderCount,
                     ISNULL(SUM(c.Amount), 0) AS TotalCollected,
                     ISNULL(SUM(CASE WHEN c.Status = 1 THEN c.Amount END), 0) AS TotalSubmitted,
                     ISNULL(SUM(CASE WHEN c.Status = 0 THEN c.Amount END), 0) AS TotalHolding
              FROM dbo.Drivers d
              LEFT JOIN dbo.CodCollections c
                     ON c.DriverId = d.DriverId
                    AND (@From IS NULL OR c.CollectedAt >= @From)
                    AND (@To IS NULL OR c.CollectedAt < @To)
              WHERE d.IsActive = 1
              GROUP BY d.DriverId, d.DriverCode, d.FullName, d.LicensePlate
              ORDER BY d.DriverCode",
            r => new CodSummaryRow
            {
                DriverId = r.GetInt("DriverId"),
                DriverCode = r.GetStr("DriverCode"),
                DriverName = r.GetStr("FullName"),
                LicensePlate = r.GetStr("LicensePlate"),
                OrderCount = r.GetInt("OrderCount"),
                TotalCollected = r.GetDec("TotalCollected"),
                TotalSubmitted = r.GetDec("TotalSubmitted"),
                TotalHolding = r.GetDec("TotalHolding")
            },
            PDate("@From", fromDate?.Date),
            PDate("@To", toDate?.Date.AddDays(1)));

    /// <summary>
    /// Xác nhận tài xế đã nộp tiền cho các khoản COD được chọn (chỉ khoản đang "Chưa nộp").
    /// Trả về số khoản được cập nhật.
    /// </summary>
    public Task<int> MarkSubmittedAsync(IEnumerable<int> codIds, int confirmedBy, string? note = null)
    {
        var ids = codIds.Distinct().ToList();
        if (ids.Count == 0) return Task.FromResult(0);

        // Chỉ ghép tên tham số do code sinh ra (@Id0, @Id1...); giá trị vẫn truyền qua SqlParameter.
        var names = ids.Select((_, i) => "@Id" + i).ToList();
        var ps = ids.Select((id, i) => P(names[i], id)).ToList();
        ps.Add(P("@By", confirmedBy));
        ps.Add(P("@Note", note));

        var sql = $@"UPDATE dbo.CodCollections
                     SET Status = 1, SubmittedAt = SYSDATETIME(), ConfirmedBy = @By, Note = COALESCE(@Note, Note)
                     WHERE Status = 0 AND CodId IN ({string.Join(", ", names)})";

        return ExecuteAsync(sql, ps.ToArray());
    }
}

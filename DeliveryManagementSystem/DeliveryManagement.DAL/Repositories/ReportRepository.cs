using DeliveryManagement.DTO.Reports;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Truy vấn tổng hợp cho Dashboard và báo cáo doanh thu.</summary>
public class ReportRepository : BaseRepository
{
    /// <summary>KPI của các đơn tạo trong ngày <paramref name="date"/>.</summary>
    public async Task<DashboardSummary> GetDashboardSummaryAsync(DateTime date)
    {
        var from = date.Date;
        var to = from.AddDays(1);

        var result = await QuerySingleAsync<DashboardSummary>(
            @"SELECT COUNT(*) AS TotalOrders,
                     ISNULL(SUM(CASE WHEN StatusId IN (0, 1) THEN 1 ELSE 0 END), 0) AS PendingOrders,
                     ISNULL(SUM(CASE WHEN StatusId IN (2, 3) THEN 1 ELSE 0 END), 0) AS DeliveringOrders,
                     ISNULL(SUM(CASE WHEN StatusId = 4 THEN 1 ELSE 0 END), 0) AS DeliveredOrders,
                     ISNULL(SUM(CASE WHEN StatusId = 5 THEN 1 ELSE 0 END), 0) AS FailedOrders,
                     ISNULL(SUM(CASE WHEN StatusId = 6 THEN 1 ELSE 0 END), 0) AS ReturnedOrders,
                     ISNULL(SUM(CASE WHEN StatusId = 7 THEN 1 ELSE 0 END), 0) AS CancelledOrders,
                     ISNULL(SUM(CASE WHEN StatusId IN (0, 1, 2, 3, 4) THEN CodAmount ELSE 0 END), 0) AS TotalCodToCollect,
                     ISNULL(SUM(CASE WHEN StatusId = 4 THEN ShippingFee ELSE 0 END), 0) AS TotalRevenue,
                     (SELECT ISNULL(SUM(Amount), 0) FROM dbo.CodCollections
                       WHERE CollectedAt >= @From AND CollectedAt < @To) AS TotalCodCollected
              FROM dbo.Orders
              WHERE CreatedAt >= @From AND CreatedAt < @To",
            r => new DashboardSummary
            {
                TotalOrders = r.GetInt("TotalOrders"),
                PendingOrders = r.GetInt("PendingOrders"),
                DeliveringOrders = r.GetInt("DeliveringOrders"),
                DeliveredOrders = r.GetInt("DeliveredOrders"),
                FailedOrders = r.GetInt("FailedOrders"),
                ReturnedOrders = r.GetInt("ReturnedOrders"),
                CancelledOrders = r.GetInt("CancelledOrders"),
                TotalCodToCollect = r.GetDec("TotalCodToCollect"),
                TotalRevenue = r.GetDec("TotalRevenue"),
                TotalCodCollected = r.GetDec("TotalCodCollected")
            },
            PDate("@From", from), PDate("@To", to));

        return result ?? new DashboardSummary();
    }

    private static PeriodStat MapPeriod(SqlDataReader r) => new()
    {
        PeriodStart = r.GetDate("PeriodStart"),
        OrderCount = r.GetInt("OrderCount"),
        DeliveredCount = r.GetInt("DeliveredCount"),
        Revenue = r.GetDec("Revenue")
    };

    /// <summary>Thống kê theo ngày trong khoảng [fromDate, toDate]. Chỉ trả về những ngày có đơn (BLL sẽ điền ngày trống).</summary>
    public Task<List<PeriodStat>> GetDailyStatsAsync(DateTime fromDate, DateTime toDate) =>
        QueryAsync<PeriodStat>(
            @"SELECT CAST(CreatedAt AS DATE) AS PeriodStart,
                     COUNT(*) AS OrderCount,
                     SUM(CASE WHEN StatusId = 4 THEN 1 ELSE 0 END) AS DeliveredCount,
                     ISNULL(SUM(CASE WHEN StatusId = 4 THEN ShippingFee ELSE 0 END), 0) AS Revenue
              FROM dbo.Orders
              WHERE CreatedAt >= @From AND CreatedAt < @To
              GROUP BY CAST(CreatedAt AS DATE)
              ORDER BY PeriodStart",
            MapPeriod, PDate("@From", fromDate.Date), PDate("@To", toDate.Date.AddDays(1)));

    /// <summary>Thống kê theo tháng của một năm.</summary>
    public Task<List<PeriodStat>> GetMonthlyStatsAsync(int year) =>
        QueryAsync<PeriodStat>(
            @"SELECT DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1) AS PeriodStart,
                     COUNT(*) AS OrderCount,
                     SUM(CASE WHEN StatusId = 4 THEN 1 ELSE 0 END) AS DeliveredCount,
                     ISNULL(SUM(CASE WHEN StatusId = 4 THEN ShippingFee ELSE 0 END), 0) AS Revenue
              FROM dbo.Orders
              WHERE CreatedAt >= @From AND CreatedAt < @To
              GROUP BY DATEFROMPARTS(YEAR(CreatedAt), MONTH(CreatedAt), 1)
              ORDER BY PeriodStart",
            MapPeriod, PDate("@From", new DateTime(year, 1, 1)), PDate("@To", new DateTime(year + 1, 1, 1)));
}

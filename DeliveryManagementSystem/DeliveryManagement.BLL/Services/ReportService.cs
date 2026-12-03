using System.Globalization;
using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Export;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.DTO.Reports;

namespace DeliveryManagement.BLL.Services;

/// <summary>Dashboard, dữ liệu biểu đồ và xuất báo cáo CSV (mở được bằng Excel).</summary>
public class ReportService
{
    private const string DateTimeFormat = "dd/MM/yyyy HH:mm";
    private const string DateFormat = "dd/MM/yyyy";

    private readonly ReportRepository _reports;
    private readonly OrderRepository _orders;
    private readonly CodRepository _cod;

    public ReportService(ReportRepository? reports = null, OrderRepository? orders = null, CodRepository? cod = null)
    {
        _reports = reports ?? new ReportRepository();
        _orders = orders ?? new OrderRepository();
        _cod = cod ?? new CodRepository();
    }

    // ------------------------------------------------------------------
    // Dashboard & biểu đồ
    // ------------------------------------------------------------------

    public Task<DashboardSummary> GetDashboardAsync(DateTime? date = null)
    {
        SessionContext.Require(Permission.ViewDashboard);
        return _reports.GetDashboardSummaryAsync((date ?? DateTime.Today).Date);
    }

    /// <summary>Số đơn và doanh thu theo ngày; những ngày không có đơn được điền 0 để biểu đồ liền mạch.</summary>
    public async Task<List<PeriodStat>> GetDailyStatsAsync(DateTime fromDate, DateTime toDate)
    {
        SessionContext.Require(Permission.ViewDashboard);
        ValidateRange(fromDate, toDate);

        var stats = (await _reports.GetDailyStatsAsync(fromDate, toDate))
            .ToDictionary(s => s.PeriodStart.Date);

        var result = new List<PeriodStat>();
        for (var d = fromDate.Date; d <= toDate.Date; d = d.AddDays(1))
            result.Add(stats.TryGetValue(d, out var s) ? s : new PeriodStat { PeriodStart = d });

        return result;
    }

    /// <summary>Số đơn và doanh thu theo 12 tháng của một năm.</summary>
    public async Task<List<PeriodStat>> GetMonthlyStatsAsync(int year)
    {
        SessionContext.Require(Permission.ViewDashboard);

        if (year < 2000 || year > 2100)
            throw new ValidationException("Year", "Năm không hợp lệ.");

        var stats = (await _reports.GetMonthlyStatsAsync(year))
            .ToDictionary(s => s.PeriodStart.Month);

        return Enumerable.Range(1, 12)
            .Select(m => stats.TryGetValue(m, out var s) ? s : new PeriodStat { PeriodStart = new DateTime(year, m, 1) })
            .ToList();
    }

    // ------------------------------------------------------------------
    // Xuất CSV
    // ------------------------------------------------------------------

    /// <summary>Xuất danh sách đơn hàng theo bộ lọc hiện tại (không phân trang). Trả về số dòng đã xuất.</summary>
    public async Task<int> ExportOrdersAsync(OrderSearchFilter filter, string filePath)
    {
        SessionContext.Require(Permission.ExportReports);

        var all = Clone(filter);
        all.PageIndex = 1;
        all.PageSize = 0;

        var orders = await _orders.SearchAsync(all);

        var headers = new[]
        {
            "Mã vận đơn", "Ngày tạo", "Người gửi", "SĐT gửi", "Địa chỉ gửi",
            "Người nhận", "SĐT nhận", "Địa chỉ nhận", "Khu vực", "Loại hàng",
            "Khối lượng (kg)", "Phí vận chuyển", "Tiền COD", "Trạng thái",
            "Tài xế", "Biển số", "Ghi chú"
        };

        var rows = orders.Select(o => new[]
        {
            CsvExporter.Text(o.TrackingCode),
            o.CreatedAt.ToString(DateTimeFormat),
            CsvExporter.Text(o.SenderName),
            CsvExporter.Phone(o.SenderPhone),
            CsvExporter.Text(o.SenderAddress),
            CsvExporter.Text(o.ReceiverName),
            CsvExporter.Phone(o.ReceiverPhone),
            CsvExporter.Text(o.ReceiverAddress),
            CsvExporter.Text(o.ZoneName),
            CsvExporter.Text(o.GoodsTypeName),
            o.WeightKg.ToString("0.##", CultureInfo.CurrentCulture),
            Money(o.ShippingFee),
            Money(o.CodAmount),
            o.StatusName,
            CsvExporter.Text(o.DriverName),
            CsvExporter.Text(o.DriverPlate),
            CsvExporter.Text(o.Note)
        });

        await CsvExporter.WriteAsync(filePath, headers, rows);
        return orders.Count;
    }

    /// <summary>Xuất báo cáo doanh thu theo ngày kèm dòng tổng cộng.</summary>
    public async Task<int> ExportRevenueReportAsync(DateTime fromDate, DateTime toDate, string filePath)
    {
        SessionContext.Require(Permission.ExportReports);

        var stats = await GetDailyStatsAsync(fromDate, toDate);

        var rows = stats.Select(s => new[]
        {
            s.PeriodStart.ToString(DateFormat),
            s.OrderCount.ToString(),
            s.DeliveredCount.ToString(),
            Money(s.Revenue)
        }).ToList();

        rows.Add(new[]
        {
            "TỔNG CỘNG",
            stats.Sum(s => s.OrderCount).ToString(),
            stats.Sum(s => s.DeliveredCount).ToString(),
            Money(stats.Sum(s => s.Revenue))
        });

        await CsvExporter.WriteAsync(filePath,
            new[] { "Ngày", "Số đơn", "Giao thành công", "Doanh thu (phí vận chuyển)" }, rows);

        return stats.Count;
    }

    /// <summary>Xuất bảng đối soát COD theo tài xế kèm dòng tổng cộng.</summary>
    public async Task<int> ExportCodSummaryAsync(DateTime? fromDate, DateTime? toDate, string filePath)
    {
        SessionContext.Require(Permission.ExportReports);

        if (fromDate.HasValue && toDate.HasValue) ValidateRange(fromDate.Value, toDate.Value);

        var summary = await _cod.GetSummaryByDriverAsync(fromDate, toDate);

        var rows = summary.Select(r => new[]
        {
            CsvExporter.Text(r.DriverCode),
            CsvExporter.Text(r.DriverName),
            CsvExporter.Text(r.LicensePlate),
            r.OrderCount.ToString(),
            Money(r.TotalCollected),
            Money(r.TotalSubmitted),
            Money(r.TotalHolding)
        }).ToList();

        rows.Add(new[]
        {
            "TỔNG CỘNG", "", "",
            summary.Sum(r => r.OrderCount).ToString(),
            Money(summary.Sum(r => r.TotalCollected)),
            Money(summary.Sum(r => r.TotalSubmitted)),
            Money(summary.Sum(r => r.TotalHolding))
        });

        await CsvExporter.WriteAsync(filePath,
            new[] { "Mã TX", "Tài xế", "Biển số", "Số đơn COD", "Đã thu", "Đã nộp", "Đang giữ" }, rows);

        return summary.Count;
    }

    // ------------------------------------------------------------------

    private static string Money(decimal value) => decimal.Round(value, 0).ToString("0", CultureInfo.InvariantCulture);

    private static void ValidateRange(DateTime from, DateTime to)
    {
        if (from.Date > to.Date)
            throw new ValidationException("FromDate", "Ngày bắt đầu không được sau ngày kết thúc.");

        if ((to.Date - from.Date).TotalDays + 1 > BusinessRules.MaxReportDays)
            throw new ValidationException("ToDate", $"Khoảng thời gian tối đa {BusinessRules.MaxReportDays} ngày.");
    }

    private static OrderSearchFilter Clone(OrderSearchFilter f) => new()
    {
        TrackingCode = f.TrackingCode,
        Phone = f.Phone,
        Status = f.Status,
        OnlyActive = f.OnlyActive,
        FromDate = f.FromDate,
        ToDate = f.ToDate,
        DriverId = f.DriverId,
        SenderId = f.SenderId,
        PageIndex = f.PageIndex,
        PageSize = f.PageSize
    };
}

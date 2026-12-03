using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Services;
using DeliveryManagement.DTO.Reports;
using DeliveryManagement.GUI.Helpers;
using DeliveryManagement.GUI.Theme;

namespace DeliveryManagement.GUI.Views;

/// <summary>
/// Tổng quan: 5 thẻ KPI của ngày được chọn + biểu đồ số đơn và doanh thu theo ngày / tháng.
/// Tự làm mới mỗi 60 giây khi đang hiển thị. Lỗi tải dữ liệu hiện ở dòng trạng thái, không bật hộp thoại gây phiền.
/// </summary>
public partial class ucDashboard : UserControl, IRefreshableView
{
    private readonly ReportService _reports = new();
    private bool _loading;

    public ucDashboard()
    {
        InitializeComponent();
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

        FlatTheme.StyleSecondaryButton(btnRefresh);

        chartOrders.AxisFormat = v => decimal.Round(v, 0).ToString("0");
        chartOrders.TooltipFormat = v => UiFormat.Number((int)v) + " đơn";
        chartRevenue.AxisFormat = UiFormat.Compact;
        chartRevenue.TooltipFormat = UiFormat.Money;

        dtpDate.MaxDate = DateTime.Today;
        dtpDate.Value = DateTime.Today;
        cboPeriod.SelectedIndex = 0;

        // Gắn sự kiện SAU khi gán giá trị ban đầu để không kích hoạt nạp dữ liệu thừa.
        dtpDate.ValueChanged += async (_, _) => await RefreshDataAsync();
        cboPeriod.SelectedIndexChanged += async (_, _) => await RefreshDataAsync();
        btnRefresh.Click += async (_, _) => await RefreshDataAsync();

        tmrAutoRefresh.Start();
    }

    private async void TmrAutoRefresh_Tick(object? sender, EventArgs e)
    {
        if (Visible && !_loading && IsHandleCreated)
            await RefreshDataAsync();
    }

    public async Task RefreshDataAsync()
    {
        if (_loading || IsDisposed) return;

        _loading = true;
        SetBusy(true);

        try
        {
            var date = dtpDate.Value.Date;
            var monthly = cboPeriod.SelectedIndex == 2;
            var days = cboPeriod.SelectedIndex == 1 ? 30 : 14;

            var summaryTask = _reports.GetDashboardAsync(date);
            var statsTask = monthly
                ? _reports.GetMonthlyStatsAsync(date.Year)
                : _reports.GetDailyStatsAsync(date.AddDays(-(days - 1)), date);

            var summary = await summaryTask;
            var stats = await statsTask;

            if (IsDisposed) return;

            ApplySummary(summary, date);
            ApplyStats(stats, monthly, days, date.Year);

            lblStatus.ForeColor = FlatTheme.TextMuted;
            lblStatus.Text = $"Cập nhật lúc {DateTime.Now:HH:mm:ss}  •  tự động làm mới mỗi 60 giây";
        }
        catch (Exception ex)
        {
            if (!ErrorMessageHelper.IsExpected(ex)) Logger.Error(ex, "Dashboard");

            if (!IsDisposed)
            {
                lblStatus.ForeColor = FlatTheme.Danger;
                lblStatus.Text = "⚠ " + ErrorMessageHelper.ToUserMessage(ex);
            }
        }
        finally
        {
            _loading = false;
            if (!IsDisposed) SetBusy(false);
        }
    }

    private void ApplySummary(DashboardSummary s, DateTime date)
    {
        var isToday = date == DateTime.Today;

        kpiTotal.Title = isToday ? "Tổng đơn hôm nay" : $"Tổng đơn ngày {date:dd/MM/yyyy}";
        kpiTotal.Value = UiFormat.Number(s.TotalOrders);
        kpiTotal.SubText = $"Chờ lấy hàng: {s.PendingOrders}";

        kpiDelivering.Value = UiFormat.Number(s.DeliveringOrders);
        kpiDelivering.SubText = "Đã lấy hàng + đang giao";

        kpiDelivered.Value = UiFormat.Number(s.DeliveredOrders);
        kpiDelivered.SubText = $"Doanh thu phí: {UiFormat.Money(s.TotalRevenue)}";

        kpiFailed.Value = UiFormat.Number(s.FailedOrders);
        kpiFailed.SubText = $"Hoàn hàng: {s.ReturnedOrders}  •  Đã hủy: {s.CancelledOrders}";

        kpiCod.Value = UiFormat.Money(s.TotalCodToCollect);
        kpiCod.SubText = $"Đã thu trong ngày: {UiFormat.Money(s.TotalCodCollected)}";

        lblTitle.Text = isToday ? "Số liệu hôm nay" : $"Số liệu ngày {date:dd/MM/yyyy}";
    }

    private void ApplyStats(List<PeriodStat> stats, bool monthly, int days, int year)
    {
        var labels = stats
            .Select(s => monthly ? $"T{s.PeriodStart.Month}" : s.PeriodStart.ToString("dd/MM"))
            .ToList();

        chartOrders.SetData(labels, stats.Select(s => (decimal)s.OrderCount).ToList());
        chartRevenue.SetData(labels, stats.Select(s => s.Revenue).ToList());

        var range = monthly ? $"năm {year}" : $"{days} ngày gần nhất";
        lblOrdersTitle.Text = $"Số lượng đơn hàng • {range}";
        lblRevenueTitle.Text = $"Doanh thu (phí vận chuyển) • {range}";
    }

    private void SetBusy(bool busy)
    {
        btnRefresh.Enabled = !busy;
        btnRefresh.Text = busy ? "Đang tải..." : "↻  Làm mới";
    }
}

namespace DeliveryManagement.DTO.Reports;

/// <summary>Thống kê theo một mốc thời gian (ngày hoặc tháng) cho biểu đồ.</summary>
public class PeriodStat
{
    public DateTime PeriodStart { get; set; }
    public int OrderCount { get; set; }
    public int DeliveredCount { get; set; }
    public decimal Revenue { get; set; }
}

namespace DeliveryManagement.DTO.Reports;

/// <summary>Số liệu KPI cho các đơn tạo trong một ngày.</summary>
public class DashboardSummary
{
    public int TotalOrders { get; set; }

    /// <summary>Chưa lấy hàng: Chờ xác nhận + Đã gán tài xế.</summary>
    public int PendingOrders { get; set; }

    /// <summary>Đang trên đường: Đã lấy hàng + Đang giao.</summary>
    public int DeliveringOrders { get; set; }

    public int DeliveredOrders { get; set; }
    public int FailedOrders { get; set; }
    public int ReturnedOrders { get; set; }
    public int CancelledOrders { get; set; }

    /// <summary>Tổng COD của các đơn còn hiệu lực (chờ, đang giao, đã giao) - tức số tiền cần thu.</summary>
    public decimal TotalCodToCollect { get; set; }

    /// <summary>Tổng COD tài xế đã thu thực tế trong ngày.</summary>
    public decimal TotalCodCollected { get; set; }

    /// <summary>Doanh thu = tổng phí vận chuyển của đơn giao thành công.</summary>
    public decimal TotalRevenue { get; set; }
}

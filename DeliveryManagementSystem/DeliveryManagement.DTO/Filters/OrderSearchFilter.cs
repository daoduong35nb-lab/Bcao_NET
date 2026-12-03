using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Filters;

/// <summary>Điều kiện tìm kiếm / lọc đa điều kiện cho đơn hàng. Điều kiện nào null thì bỏ qua.</summary>
public class OrderSearchFilter
{
    public string? TrackingCode { get; set; }

    /// <summary>Tìm theo SĐT người gửi HOẶC người nhận.</summary>
    public string? Phone { get; set; }

    public OrderStatus? Status { get; set; }

    /// <summary>Chỉ lấy đơn đang xử lý: Đã gán / Đã lấy / Đang giao.</summary>
    public bool OnlyActive { get; set; }

    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }   // bao gồm cả ngày ToDate

    public int? DriverId { get; set; }
    public int? SenderId { get; set; }

    /// <summary>Phân trang: PageSize = 0 nghĩa là lấy tất cả.</summary>
    public int PageIndex { get; set; } = 1;
    public int PageSize { get; set; } = 0;
}

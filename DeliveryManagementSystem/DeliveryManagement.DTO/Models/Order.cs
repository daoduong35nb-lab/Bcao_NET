using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

public class Order
{
    public int OrderId { get; set; }
    public string TrackingCode { get; set; } = string.Empty;

    public int? SenderId { get; set; }
    public string SenderName { get; set; } = string.Empty;
    public string SenderPhone { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;

    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;

    public int ZoneId { get; set; }
    public int GoodsTypeId { get; set; }
    public decimal WeightKg { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal CodAmount { get; set; }
    public string? Note { get; set; }

    public OrderStatus Status { get; set; } = OrderStatus.Pending;
    public int? DriverId { get; set; }
    public string? FailReason { get; set; }

    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }

    // Thông tin hiển thị (JOIN)
    public string ZoneName { get; set; } = string.Empty;
    public string GoodsTypeName { get; set; } = string.Empty;
    public string? DriverName { get; set; }
    public string? DriverPlate { get; set; }
    public string CreatedByName { get; set; } = string.Empty;

    public string StatusName => Status.ToDisplayName();
}

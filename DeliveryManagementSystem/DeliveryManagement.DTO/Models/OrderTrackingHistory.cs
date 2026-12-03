using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

public class OrderTrackingHistory
{
    public long HistoryId { get; set; }
    public int OrderId { get; set; }
    public OrderStatus? OldStatus { get; set; }
    public OrderStatus NewStatus { get; set; }
    public string? Note { get; set; }
    public int ChangedBy { get; set; }
    public string ChangedByName { get; set; } = string.Empty;
    public DateTime ChangedAt { get; set; }

    public string OldStatusName => OldStatus?.ToDisplayName() ?? "(Tạo mới)";
    public string NewStatusName => NewStatus.ToDisplayName();
}

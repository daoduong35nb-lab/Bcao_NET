using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

public class CodCollection
{
    public int CodId { get; set; }
    public int OrderId { get; set; }
    public string TrackingCode { get; set; } = string.Empty;
    public string ReceiverName { get; set; } = string.Empty;
    public int DriverId { get; set; }
    public string DriverName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime CollectedAt { get; set; }
    public CodStatus Status { get; set; }
    public DateTime? SubmittedAt { get; set; }
    public int? ConfirmedBy { get; set; }
    public string? ConfirmedByName { get; set; }
    public string? Note { get; set; }

    public string StatusName => Status.ToDisplayName();
}

using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

public class Driver
{
    public int DriverId { get; set; }
    public string DriverCode { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? Username { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? IdCardNumber { get; set; }
    public string LicensePlate { get; set; } = string.Empty;
    public string? VehicleType { get; set; }
    public int? ZoneId { get; set; }
    public string? ZoneName { get; set; }
    public DriverStatus Status { get; set; } = DriverStatus.Ready;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    /// <summary>Số đơn đang xử lý (đã gán / đã lấy / đang giao).</summary>
    public int ActiveOrderCount { get; set; }

    public string StatusName => Status.ToDisplayName();

    public override string ToString() => $"{FullName} ({LicensePlate})";
}

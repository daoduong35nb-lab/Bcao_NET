namespace DeliveryManagement.DTO.Models;

public class Zone
{
    public int ZoneId { get; set; }
    public string ZoneCode { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public override string ToString() => ZoneName;
}

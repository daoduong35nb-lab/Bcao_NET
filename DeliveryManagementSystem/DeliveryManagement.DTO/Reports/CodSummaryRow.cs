namespace DeliveryManagement.DTO.Reports;

/// <summary>Một dòng đối soát COD theo tài xế.</summary>
public class CodSummaryRow
{
    public int DriverId { get; set; }
    public string DriverCode { get; set; } = string.Empty;
    public string DriverName { get; set; } = string.Empty;
    public string LicensePlate { get; set; } = string.Empty;
    public int OrderCount { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal TotalSubmitted { get; set; }
    public decimal TotalHolding { get; set; }
}

namespace DeliveryManagement.DTO.Models;

/// <summary>
/// Biểu phí theo khu vực: Phí = BaseFee + số bậc 0.5kg vượt BaseWeightKg * ExtraFeePer500g.
/// (Công thức tính nằm ở lớp BLL.)
/// </summary>
public class ShippingFeeRule
{
    public int RuleId { get; set; }
    public int ZoneId { get; set; }
    public string ZoneName { get; set; } = string.Empty;
    public decimal BaseWeightKg { get; set; }
    public decimal BaseFee { get; set; }
    public decimal ExtraFeePer500g { get; set; }
}

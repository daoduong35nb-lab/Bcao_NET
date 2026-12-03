namespace DeliveryManagement.DTO.Models;

public class GoodsType
{
    public int GoodsTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Surcharge { get; set; }
    public string? Description { get; set; }

    public override string ToString() => Name;
}

using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Workflow;

/// <summary>
/// Phí vận chuyển = BaseFee (đã gồm BaseWeightKg đầu tiên)
///                + số bậc 0.5kg vượt * ExtraFeePer500g
///                + phụ phí loại hàng.
/// Ví dụ nội thành (15.000đ / 1kg đầu, +2.500đ mỗi 0.5kg), hàng thường 1.5kg => 15.000 + 1*2.500 = 17.500đ.
/// </summary>
public static class FeeCalculator
{
    public static decimal Calculate(ShippingFeeRule rule, GoodsType goods, decimal weightKg)
    {
        if (weightKg <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightKg), "Khối lượng phải lớn hơn 0.");

        var extraWeight = Math.Max(0m, weightKg - rule.BaseWeightKg);
        var steps = (int)Math.Ceiling(extraWeight / BusinessRules.WeightStepKg);

        return rule.BaseFee + steps * rule.ExtraFeePer500g + goods.Surcharge;
    }
}

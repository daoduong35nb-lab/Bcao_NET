using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Danh mục dùng chung: khu vực, loại hàng, biểu phí.</summary>
public class LookupService
{
    private readonly LookupRepository _lookup;

    public LookupService(LookupRepository? lookup = null)
    {
        _lookup = lookup ?? new LookupRepository();
    }

    public Task<List<Zone>> GetZonesAsync()
    {
        SessionContext.RequireLogin();
        return _lookup.GetZonesAsync();
    }

    public Task<List<GoodsType>> GetGoodsTypesAsync()
    {
        SessionContext.RequireLogin();
        return _lookup.GetGoodsTypesAsync();
    }

    public Task<List<ShippingFeeRule>> GetFeeRulesAsync()
    {
        SessionContext.RequireLogin();
        return _lookup.GetFeeRulesAsync();
    }

    public async Task UpdateFeeRuleAsync(ShippingFeeRule rule)
    {
        SessionContext.Require(Permission.ManageFeeRules);

        new ValidationBuilder()
            .Check(rule.BaseWeightKg > 0 && rule.BaseWeightKg <= BusinessRules.MaxWeightKg,
                nameof(ShippingFeeRule.BaseWeightKg), "Khối lượng tính phí cơ bản phải lớn hơn 0.")
            .Check(rule.BaseFee >= 0 && rule.BaseFee <= BusinessRules.MaxFeeValue,
                nameof(ShippingFeeRule.BaseFee), "Phí cơ bản không hợp lệ.")
            .Check(rule.ExtraFeePer500g >= 0 && rule.ExtraFeePer500g <= BusinessRules.MaxFeeValue,
                nameof(ShippingFeeRule.ExtraFeePer500g), "Phí vượt cân không hợp lệ.")
            .ThrowIfInvalid();

        if (!await _lookup.UpdateFeeRuleAsync(rule))
            throw new BusinessException("Không tìm thấy biểu phí cần cập nhật.");
    }
}

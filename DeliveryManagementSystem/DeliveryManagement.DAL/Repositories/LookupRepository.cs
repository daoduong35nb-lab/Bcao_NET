using DeliveryManagement.DTO.Models;
using Microsoft.Data.SqlClient;

namespace DeliveryManagement.DAL.Repositories;

/// <summary>Dữ liệu danh mục: khu vực, loại hàng, biểu phí vận chuyển.</summary>
public class LookupRepository : BaseRepository
{
    private static Zone MapZone(SqlDataReader r) => new()
    {
        ZoneId = r.GetInt("ZoneId"),
        ZoneCode = r.GetStr("ZoneCode"),
        ZoneName = r.GetStr("ZoneName"),
        IsActive = r.GetBool("IsActive")
    };

    private static GoodsType MapGoods(SqlDataReader r) => new()
    {
        GoodsTypeId = r.GetInt("GoodsTypeId"),
        Name = r.GetStr("Name"),
        Surcharge = r.GetDec("Surcharge"),
        Description = r.GetStrOrNull("Description")
    };

    private const string FeeSelect = @"
SELECT f.RuleId, f.ZoneId, z.ZoneName, f.BaseWeightKg, f.BaseFee, f.ExtraFeePer500g
FROM dbo.ShippingFeeRules f
JOIN dbo.Zones z ON z.ZoneId = f.ZoneId ";

    private static ShippingFeeRule MapFee(SqlDataReader r) => new()
    {
        RuleId = r.GetInt("RuleId"),
        ZoneId = r.GetInt("ZoneId"),
        ZoneName = r.GetStr("ZoneName"),
        BaseWeightKg = r.GetDec("BaseWeightKg"),
        BaseFee = r.GetDec("BaseFee"),
        ExtraFeePer500g = r.GetDec("ExtraFeePer500g")
    };

    public Task<List<Zone>> GetZonesAsync(bool activeOnly = true) =>
        QueryAsync<Zone>(
            "SELECT ZoneId, ZoneCode, ZoneName, IsActive FROM dbo.Zones " +
            (activeOnly ? "WHERE IsActive = 1 " : "") + "ORDER BY ZoneId",
            MapZone);

    public Task<List<GoodsType>> GetGoodsTypesAsync() =>
        QueryAsync<GoodsType>(
            "SELECT GoodsTypeId, Name, Surcharge, Description FROM dbo.GoodsTypes ORDER BY GoodsTypeId",
            MapGoods);

    public Task<List<ShippingFeeRule>> GetFeeRulesAsync() =>
        QueryAsync<ShippingFeeRule>(FeeSelect + "ORDER BY f.ZoneId", MapFee);

    public Task<ShippingFeeRule?> GetFeeRuleByZoneAsync(int zoneId) =>
        QuerySingleAsync<ShippingFeeRule>(FeeSelect + "WHERE f.ZoneId = @ZoneId", MapFee, P("@ZoneId", zoneId));

    public Task<GoodsType?> GetGoodsTypeByIdAsync(int goodsTypeId) =>
        QuerySingleAsync<GoodsType>(
            "SELECT GoodsTypeId, Name, Surcharge, Description FROM dbo.GoodsTypes WHERE GoodsTypeId = @Id",
            MapGoods, P("@Id", goodsTypeId));

    public async Task<bool> UpdateFeeRuleAsync(ShippingFeeRule rule) =>
        await ExecuteAsync(
            @"UPDATE dbo.ShippingFeeRules
              SET BaseWeightKg = @BaseWeight, BaseFee = @BaseFee, ExtraFeePer500g = @Extra
              WHERE RuleId = @RuleId",
            P("@BaseWeight", rule.BaseWeightKg), P("@BaseFee", rule.BaseFee),
            P("@Extra", rule.ExtraFeePer500g), P("@RuleId", rule.RuleId)) > 0;
}

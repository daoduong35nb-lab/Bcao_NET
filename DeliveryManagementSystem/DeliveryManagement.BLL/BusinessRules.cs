namespace DeliveryManagement.BLL;

/// <summary>Các hằng số nghiệp vụ tập trung một chỗ để dễ điều chỉnh.</summary>
public static class BusinessRules
{
    public const decimal MaxWeightKg = 500m;
    public const decimal MaxCodAmount = 50_000_000m;
    public const decimal MaxFeeValue = 10_000_000m;

    /// <summary>Bậc tính phí vượt cân (kg).</summary>
    public const decimal WeightStepKg = 0.5m;

    public const int MinPasswordLength = 8;
    public const int MaxLoginAttempts = 5;
    public const int LockoutMinutes = 5;

    /// <summary>Số ngày tối đa của một báo cáo theo ngày.</summary>
    public const int MaxReportDays = 366;
}

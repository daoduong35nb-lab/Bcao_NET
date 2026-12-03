namespace DeliveryManagement.DTO.Enums;

/// <summary>Chuyển enum sang tên hiển thị tiếng Việt (dùng cho lưới, combobox, báo cáo).</summary>
public static class EnumExtensions
{
    public static string ToDisplayName(this OrderStatus status) => status switch
    {
        OrderStatus.Pending => "Chờ xác nhận",
        OrderStatus.Assigned => "Đã gán tài xế",
        OrderStatus.PickedUp => "Đã lấy hàng",
        OrderStatus.Delivering => "Đang giao",
        OrderStatus.Delivered => "Giao thành công",
        OrderStatus.Failed => "Giao thất bại",
        OrderStatus.Returned => "Hoàn hàng",
        OrderStatus.Cancelled => "Đã hủy",
        _ => status.ToString()
    };

    public static string ToDisplayName(this DriverStatus status) => status switch
    {
        DriverStatus.Ready => "Sẵn sàng",
        DriverStatus.Delivering => "Đang giao",
        DriverStatus.Off => "Nghỉ",
        _ => status.ToString()
    };

    public static string ToDisplayName(this CodStatus status) => status switch
    {
        CodStatus.Holding => "Chưa nộp",
        CodStatus.Submitted => "Đã nộp",
        _ => status.ToString()
    };

    public static string ToDisplayName(this UserRole role) => role switch
    {
        UserRole.Admin => "Quản trị viên",
        UserRole.Dispatcher => "Điều phối viên",
        UserRole.Driver => "Tài xế",
        _ => role.ToString()
    };
}

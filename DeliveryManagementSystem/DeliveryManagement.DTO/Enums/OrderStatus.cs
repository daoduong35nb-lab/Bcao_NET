namespace DeliveryManagement.DTO.Enums;

/// <summary>Trạng thái đơn hàng. Giá trị khớp bảng OrderStatuses.</summary>
public enum OrderStatus : byte
{
    Pending = 0,     // Chờ xác nhận
    Assigned = 1,    // Đã gán tài xế
    PickedUp = 2,    // Đã lấy hàng
    Delivering = 3,  // Đang giao
    Delivered = 4,   // Giao thành công
    Failed = 5,      // Giao thất bại
    Returned = 6,    // Hoàn hàng
    Cancelled = 7    // Đã hủy
}

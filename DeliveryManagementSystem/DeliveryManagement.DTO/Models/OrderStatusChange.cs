using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

/// <summary>
/// Yêu cầu đổi trạng thái đơn hàng. DAL sẽ thực hiện trong MỘT transaction:
/// cập nhật đơn + ghi lịch sử + (nếu giao thành công) tạo bản ghi COD + đồng bộ trạng thái tài xế.
/// Việc kiểm tra luồng trạng thái hợp lệ do BLL đảm nhiệm.
/// </summary>
public class OrderStatusChange
{
    public int OrderId { get; set; }

    /// <summary>Trạng thái BLL đã đọc trước đó; dùng để phát hiện xung đột khi nhiều người cùng cập nhật.</summary>
    public OrderStatus ExpectedOldStatus { get; set; }

    public OrderStatus NewStatus { get; set; }

    /// <summary>Chỉ đặt khi gán / đổi tài xế. Null = giữ nguyên tài xế hiện tại.</summary>
    public int? DriverId { get; set; }

    public string? Note { get; set; }

    /// <summary>Lý do thất bại / hoàn / hủy. Null = giữ nguyên.</summary>
    public string? FailReason { get; set; }

    public int ChangedBy { get; set; }
}

public enum StatusChangeResult
{
    Success,
    NotFound,
    /// <summary>Trạng thái hiện tại trong CSDL khác ExpectedOldStatus (đã có người khác cập nhật).</summary>
    Conflict
}

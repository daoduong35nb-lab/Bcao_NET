using DeliveryManagement.BLL.Security;
using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.BLL.Workflow;

/// <summary>
/// Luồng trạng thái chặt chẽ của đơn hàng:
///   Chờ xác nhận -> Đã gán tài xế -> Đã lấy hàng -> Đang giao -> Giao thành công
///                                                          └-> Giao thất bại -> Đang giao (giao lại) | Hoàn hàng
///                                                          └-> Hoàn hàng
///   Chờ xác nhận / Đã gán tài xế -> Đã hủy;   Đã gán tài xế -> Đã gán tài xế (đổi tài xế)
/// </summary>
public static class OrderWorkflow
{
    private static readonly Dictionary<OrderStatus, OrderStatus[]> Transitions = new()
    {
        [OrderStatus.Pending] = new[] { OrderStatus.Assigned, OrderStatus.Cancelled },
        [OrderStatus.Assigned] = new[] { OrderStatus.Assigned, OrderStatus.PickedUp, OrderStatus.Cancelled },
        [OrderStatus.PickedUp] = new[] { OrderStatus.Delivering },
        [OrderStatus.Delivering] = new[] { OrderStatus.Delivered, OrderStatus.Failed, OrderStatus.Returned },
        [OrderStatus.Failed] = new[] { OrderStatus.Delivering, OrderStatus.Returned },
        [OrderStatus.Delivered] = Array.Empty<OrderStatus>(),
        [OrderStatus.Returned] = Array.Empty<OrderStatus>(),
        [OrderStatus.Cancelled] = Array.Empty<OrderStatus>()
    };

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        Transitions.TryGetValue(from, out var targets) && targets.Contains(to);

    public static bool IsFinal(OrderStatus status) =>
        !Transitions.TryGetValue(status, out var targets) || targets.Length == 0;

    /// <summary>Thất bại / hoàn / hủy bắt buộc phải có lý do.</summary>
    public static bool RequiresReason(OrderStatus target) =>
        target is OrderStatus.Failed or OrderStatus.Returned or OrderStatus.Cancelled;

    /// <summary>Quyền cần có để chuyển đơn sang trạng thái đích.</summary>
    public static Permission RequiredPermission(OrderStatus target) => target switch
    {
        OrderStatus.Assigned => Permission.AssignDriver,
        OrderStatus.Cancelled => Permission.CancelOrder,
        _ => Permission.UpdateDeliveryStatus
    };

    /// <summary>Các trạng thái đích mà vai trò này được phép chuyển tới (GUI dùng để hiện nút thao tác).</summary>
    public static IReadOnlyList<OrderStatus> GetAllowedTargets(OrderStatus from, UserRole role) =>
        Transitions.TryGetValue(from, out var targets)
            ? targets.Where(t => PermissionService.HasPermission(role, RequiredPermission(t))).ToList()
            : new List<OrderStatus>();

    public static string DefaultNote(OrderStatus target) => target switch
    {
        OrderStatus.PickedUp => "Tài xế đã lấy hàng",
        OrderStatus.Delivering => "Bắt đầu giao hàng",
        OrderStatus.Delivered => "Giao hàng thành công",
        _ => target.ToDisplayName()
    };
}

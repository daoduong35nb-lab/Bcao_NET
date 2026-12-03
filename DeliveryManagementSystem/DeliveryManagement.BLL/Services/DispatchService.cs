using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Workflow;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Điều phối: gán / đổi tài xế, cập nhật hành trình, hủy đơn theo đúng luồng trạng thái và phân quyền.</summary>
public class DispatchService
{
    private readonly OrderRepository _orders;
    private readonly DriverRepository _drivers;

    public DispatchService(OrderRepository? orders = null, DriverRepository? drivers = null)
    {
        _orders = orders ?? new OrderRepository();
        _drivers = drivers ?? new DriverRepository();
    }

    /// <summary>Tài xế có thể nhận đơn (đang hoạt động, không nghỉ); tài xế đúng khu vực được xếp trước.</summary>
    public Task<List<Driver>> GetAvailableDriversAsync(int? zoneId = null, bool onlyReady = false)
    {
        SessionContext.Require(Permission.AssignDriver);
        return _drivers.GetAvailableAsync(zoneId, onlyReady);
    }

    /// <summary>Các thao tác (trạng thái đích) người dùng hiện tại được phép làm với đơn này - GUI dùng để hiện nút.</summary>
    public IReadOnlyList<OrderStatus> GetAllowedActions(Order order)
    {
        SessionContext.RequireLogin();

        var targets = OrderWorkflow.GetAllowedTargets(order.Status, SessionContext.Role);

        // Tài xế chỉ được thao tác với đơn của mình.
        if (SessionContext.Role == UserRole.Driver &&
            (order.DriverId is null || order.DriverId != SessionContext.DriverId))
            return Array.Empty<OrderStatus>();

        return targets;
    }

    /// <summary>Gán tài xế cho đơn "Chờ xác nhận", hoặc đổi tài xế khi đơn đang "Đã gán tài xế".</summary>
    public async Task<Order> AssignDriverAsync(int orderId, int driverId)
    {
        SessionContext.Require(Permission.AssignDriver);

        var order = await LoadOrderAsync(orderId);

        if (order.Status is not (OrderStatus.Pending or OrderStatus.Assigned))
            throw new BusinessException(
                $"Đơn đang ở trạng thái \"{order.StatusName}\" nên không thể gán hoặc đổi tài xế.");

        var driver = await _drivers.GetByIdAsync(driverId) ?? throw new BusinessException("Không tìm thấy tài xế.");

        if (!driver.IsActive)
            throw new BusinessException("Tài xế này đã ngừng hoạt động.");
        if (driver.Status == DriverStatus.Off)
            throw new BusinessException($"Tài xế {driver.FullName} đang nghỉ, không thể nhận đơn.");
        if (order.Status == OrderStatus.Assigned && order.DriverId == driverId)
            throw new BusinessException("Đơn hàng đã được gán cho tài xế này.");

        var note = order.Status == OrderStatus.Pending
            ? $"Gán tài xế {driver.FullName} ({driver.LicensePlate})"
            : $"Đổi tài xế từ {order.DriverName} sang {driver.FullName} ({driver.LicensePlate})";

        await ApplyAsync(new OrderStatusChange
        {
            OrderId = orderId,
            ExpectedOldStatus = order.Status,
            NewStatus = OrderStatus.Assigned,
            DriverId = driverId,
            Note = note,
            ChangedBy = SessionContext.UserId
        });

        return await LoadOrderAsync(orderId);
    }

    /// <summary>
    /// Cập nhật trạng thái hành trình: Đã lấy hàng, Đang giao, Giao thành công, Giao thất bại, Hoàn hàng, Đã hủy.
    /// Thất bại / hoàn / hủy bắt buộc nhập lý do vào <paramref name="note"/>.
    /// (Gán tài xế dùng <see cref="AssignDriverAsync"/>.)
    /// </summary>
    public async Task<Order> UpdateStatusAsync(int orderId, OrderStatus newStatus, string? note = null)
    {
        SessionContext.RequireLogin();

        if (newStatus == OrderStatus.Assigned)
            throw new BusinessException("Hãy dùng chức năng \"Gán tài xế\" để gán hoặc đổi tài xế.");

        SessionContext.Require(OrderWorkflow.RequiredPermission(newStatus));

        var order = await LoadOrderAsync(orderId);
        OrderAccess.EnsureCanAccess(order);

        if (!OrderWorkflow.CanTransition(order.Status, newStatus))
            throw new BusinessException(
                $"Không thể chuyển đơn từ \"{order.StatusName}\" sang \"{newStatus.ToDisplayName()}\".");

        note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();

        if (OrderWorkflow.RequiresReason(newStatus))
        {
            if (note is null)
                throw new ValidationException("Note", $"Vui lòng nhập lý do cho trạng thái \"{newStatus.ToDisplayName()}\".");
            if (note.Length > 255)
                throw new ValidationException("Note", "Lý do tối đa 255 ký tự.");
        }

        if (order.DriverId is null && newStatus is not OrderStatus.Cancelled)
            throw new BusinessException("Đơn hàng chưa được gán tài xế.");

        await ApplyAsync(new OrderStatusChange
        {
            OrderId = orderId,
            ExpectedOldStatus = order.Status,
            NewStatus = newStatus,
            Note = note ?? OrderWorkflow.DefaultNote(newStatus),
            FailReason = OrderWorkflow.RequiresReason(newStatus) ? note : null,
            ChangedBy = SessionContext.UserId
        });

        return await LoadOrderAsync(orderId);
    }

    /// <summary>Hủy đơn (chỉ khi đơn "Chờ xác nhận" hoặc "Đã gán tài xế"); bắt buộc có lý do.</summary>
    public Task<Order> CancelOrderAsync(int orderId, string? reason) =>
        UpdateStatusAsync(orderId, OrderStatus.Cancelled, reason);

    // ------------------------------------------------------------------

    private async Task<Order> LoadOrderAsync(int orderId) =>
        await _orders.GetByIdAsync(orderId) ?? throw new BusinessException("Không tìm thấy đơn hàng.");

    private async Task ApplyAsync(OrderStatusChange change)
    {
        var result = await _orders.ChangeStatusAsync(change);

        switch (result)
        {
            case StatusChangeResult.Success:
                return;
            case StatusChangeResult.NotFound:
                throw new BusinessException("Không tìm thấy đơn hàng.");
            default:
                throw new BusinessException(
                    "Đơn hàng vừa được người khác cập nhật. Vui lòng tải lại dữ liệu rồi thử lại.");
        }
    }
}

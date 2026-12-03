using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Security;

/// <summary>Kiểm soát truy cập ở mức từng đơn: tài xế chỉ được thao tác với đơn của chính mình.</summary>
internal static class OrderAccess
{
    public static void EnsureCanAccess(Order order)
    {
        if (SessionContext.Role == UserRole.Driver &&
            (order.DriverId is null || order.DriverId != SessionContext.DriverId))
        {
            throw new PermissionDeniedException("Bạn chỉ được thao tác với đơn hàng được giao cho mình.");
        }
    }
}

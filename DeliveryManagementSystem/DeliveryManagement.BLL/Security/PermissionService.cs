using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.BLL.Security;

/// <summary>Bảng phân quyền theo vai trò (RBAC). Muốn đổi quyền chỉ cần sửa tại đây.</summary>
public static class PermissionService
{
    private static readonly Dictionary<UserRole, HashSet<Permission>> Map = new()
    {
        [UserRole.Admin] = new HashSet<Permission>(Enum.GetValues<Permission>()),

        [UserRole.Dispatcher] = new HashSet<Permission>
        {
            Permission.ViewDashboard,
            Permission.ViewOrders, Permission.CreateOrder, Permission.EditOrder, Permission.CancelOrder,
            Permission.AssignDriver, Permission.UpdateDeliveryStatus, Permission.PrintWaybill,
            Permission.ManageCustomers,
            Permission.ViewDrivers, Permission.ChangeDriverStatus,
            Permission.ViewCodReport, Permission.ConfirmCodSubmission, Permission.ExportReports
        },

        [UserRole.Driver] = new HashSet<Permission>
        {
            Permission.ViewOwnOrders, Permission.UpdateDeliveryStatus,
            Permission.PrintWaybill, Permission.ViewOwnCod
        }
    };

    public static bool HasPermission(UserRole role, Permission permission) =>
        Map.TryGetValue(role, out var set) && set.Contains(permission);

    public static IReadOnlyCollection<Permission> GetPermissions(UserRole role) =>
        Map.TryGetValue(role, out var set) ? set : new HashSet<Permission>();
}

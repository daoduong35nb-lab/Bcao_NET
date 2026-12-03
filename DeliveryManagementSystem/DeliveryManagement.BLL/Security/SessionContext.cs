using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Security;

/// <summary>Phiên đăng nhập hiện tại của ứng dụng desktop (một người dùng tại một thời điểm).</summary>
public static class SessionContext
{
    private static User? _current;

    public static User? CurrentUser => _current;
    public static bool IsAuthenticated => _current != null;

    public static int UserId => Current.UserId;
    public static string FullName => Current.FullName;
    public static UserRole Role => Current.Role;

    /// <summary>Mã tài xế của người đang đăng nhập (null nếu không phải tài xế).</summary>
    public static int? DriverId => Current.DriverId;

    public static event EventHandler? SessionChanged;

    private static User Current =>
        _current ?? throw new PermissionDeniedException("Phiên đăng nhập đã hết hạn. Vui lòng đăng nhập lại.");

    internal static void SignIn(User user)
    {
        _current = user;
        SessionChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void SignOut()
    {
        _current = null;
        SessionChanged?.Invoke(null, EventArgs.Empty);
    }

    public static bool Has(Permission permission) =>
        _current != null && PermissionService.HasPermission(_current.Role, permission);

    public static void RequireLogin()
    {
        if (_current == null)
            throw new PermissionDeniedException("Vui lòng đăng nhập để tiếp tục.");
    }

    public static void Require(Permission permission)
    {
        RequireLogin();
        if (!PermissionService.HasPermission(_current!.Role, permission))
            throw new PermissionDeniedException();
    }

    /// <summary>Yêu cầu có ÍT NHẤT MỘT trong các quyền.</summary>
    public static void RequireAny(params Permission[] permissions)
    {
        RequireLogin();
        if (!permissions.Any(p => PermissionService.HasPermission(_current!.Role, p)))
            throw new PermissionDeniedException();
    }
}

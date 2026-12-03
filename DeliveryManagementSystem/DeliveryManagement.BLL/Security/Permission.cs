namespace DeliveryManagement.BLL.Security;

/// <summary>Các quyền chi tiết. GUI dùng để ẩn/hiện menu, BLL dùng để chặn thao tác.</summary>
public enum Permission
{
    ManageUsers,
    ManageFeeRules,

    ViewDashboard,

    ViewOrders,          // xem mọi đơn hàng
    ViewOwnOrders,       // chỉ xem đơn được giao cho mình (tài xế)
    CreateOrder,
    EditOrder,
    CancelOrder,
    AssignDriver,
    UpdateDeliveryStatus,
    PrintWaybill,

    ManageCustomers,

    ViewDrivers,
    ManageDrivers,       // thêm / sửa / ngừng hoạt động tài xế
    ChangeDriverStatus,  // đặt Sẵn sàng / Nghỉ

    ViewCodReport,
    ViewOwnCod,
    ConfirmCodSubmission,
    ExportReports
}

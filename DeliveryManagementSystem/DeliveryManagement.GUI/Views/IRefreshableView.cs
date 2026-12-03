namespace DeliveryManagement.GUI.Views;

/// <summary>Màn hình (UserControl) có dữ liệu cần nạp lại mỗi khi được mở.</summary>
public interface IRefreshableView
{
    Task RefreshDataAsync();
}

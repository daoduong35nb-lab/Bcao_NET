# Delivery Management System (WinForms, .NET 8, SQL Server)

Hệ thống Quản lý Giao hàng theo mô hình 3 lớp. Đã hoàn thành đủ 4 giai đoạn.

## Cấu trúc
- DeliveryManagement.DTO : enum, model, filter, report DTO
- DeliveryManagement.DAL : kết nối + repository (ADO.NET, Microsoft.Data.SqlClient, truy vấn tham số hóa)
- DeliveryManagement.BLL : nghiệp vụ, validate, phân quyền (RBAC), luồng trạng thái, tính phí, xuất CSV
- DeliveryManagement.GUI : WinForms
    Đăng nhập, Dashboard, Quản lý đơn hàng (+ in phiếu vận đơn), Khách hàng, Tài xế, Đối soát COD

## Chạy ứng dụng
1. Chạy DeliveryManagementDB.sql trong SSMS / sqlcmd để tạo CSDL và dữ liệu mẫu.
2. Mở DeliveryManagementSystem.sln bằng Visual Studio 2022 (workload ".NET desktop development").
3. Sửa chuỗi kết nối trong DeliveryManagement.GUI/appsettings.json nếu cần:
   - SQL Express : Server=.\SQLEXPRESS;Database=DeliveryManagementDB;Trusted_Connection=True;TrustServerCertificate=True;
   - SQL login   : Server=localhost;Database=DeliveryManagementDB;User Id=sa;Password=***;TrustServerCertificate=True;
4. Đặt DeliveryManagement.GUI làm Startup Project rồi nhấn F5.
   Dòng lệnh: dotnet build  /  dotnet run --project DeliveryManagement.GUI

## Tài khoản mẫu
| Tài khoản  | Mật khẩu     | Vai trò        |
|------------|--------------|----------------|
| admin      | Admin@123    | Admin          |
| dieuphoi1  | Dieuphoi@123 | Điều phối viên |
| tx01..tx03 | Taixe@123    | Tài xế         |

Log lỗi: %LocalAppData%\DeliveryManagement\logs

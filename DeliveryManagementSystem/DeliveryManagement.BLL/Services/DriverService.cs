using System.Text.RegularExpressions;
using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

public class DriverService
{
    private static readonly Regex UsernamePattern = new(@"^[A-Za-z0-9_.]{3,50}$", RegexOptions.Compiled);
    private static readonly Regex IdCardPattern = new(@"^\d{9,12}$", RegexOptions.Compiled);

    private readonly DriverRepository _drivers;
    private readonly UserRepository _users;

    public DriverService(DriverRepository? drivers = null, UserRepository? users = null)
    {
        _drivers = drivers ?? new DriverRepository();
        _users = users ?? new UserRepository();
    }

    public Task<List<Driver>> GetAllAsync(string? keyword = null, DriverStatus? status = null, bool includeInactive = false)
    {
        SessionContext.Require(Permission.ViewDrivers);
        return _drivers.GetAllAsync(keyword, status, includeInactive);
    }

    public async Task<Driver> GetByIdAsync(int driverId)
    {
        SessionContext.Require(Permission.ViewDrivers);
        return await _drivers.GetByIdAsync(driverId) ?? throw new BusinessException("Không tìm thấy tài xế.");
    }

    /// <summary>
    /// Thêm tài xế. Nếu truyền username + password, hệ thống tạo luôn tài khoản đăng nhập vai trò Tài xế và gắn vào hồ sơ.
    /// </summary>
    public async Task<Driver> CreateAsync(Driver driver, string? username = null, string? password = null)
    {
        SessionContext.Require(Permission.ManageDrivers);
        Normalize(driver);

        var validation = BuildValidation(driver);
        var createAccount = !string.IsNullOrWhiteSpace(username);

        if (createAccount)
        {
            username = username!.Trim();
            var strengthError = PasswordHasher.ValidateStrength(password);
            validation
                .Check(UsernamePattern.IsMatch(username), "Username",
                    "Tên đăng nhập gồm 3-50 ký tự: chữ, số, dấu chấm hoặc gạch dưới.")
                .Check(strengthError is null, "Password", strengthError ?? string.Empty);
        }

        validation.ThrowIfInvalid();

        int? createdUserId = null;
        if (createAccount)
        {
            if (await _users.UsernameExistsAsync(username!))
                throw new ValidationException("Username", "Tên đăng nhập đã tồn tại.");

            var salt = PasswordHasher.GenerateSalt();
            var user = new User
            {
                Username = username!,
                PasswordSalt = salt,
                PasswordHash = PasswordHasher.Hash(password!, salt),
                FullName = driver.FullName,
                Phone = driver.Phone,
                Role = UserRole.Driver,
                IsActive = true
            };
            createdUserId = await _users.InsertAsync(user);
            driver.UserId = createdUserId;
        }

        try
        {
            driver.Status = DriverStatus.Ready;
            return await _drivers.InsertAsync(driver);
        }
        catch (DataAccessException) when (createdUserId.HasValue)
        {
            // Không để lại tài khoản "mồ côi" còn đăng nhập được.
            await _users.SetActiveAsync(createdUserId.Value, false);
            throw;
        }
    }

    public async Task UpdateAsync(Driver driver)
    {
        SessionContext.Require(Permission.ManageDrivers);
        Normalize(driver);
        BuildValidation(driver).ThrowIfInvalid();

        if (!await _drivers.UpdateAsync(driver))
            throw new BusinessException("Không tìm thấy tài xế cần cập nhật.");
    }

    /// <summary>
    /// Đặt trạng thái thủ công: chỉ Sẵn sàng hoặc Nghỉ. Trạng thái "Đang giao" do hệ thống tự cập nhật theo đơn hàng.
    /// </summary>
    public async Task SetStatusAsync(int driverId, DriverStatus status)
    {
        SessionContext.Require(Permission.ChangeDriverStatus);

        if (status == DriverStatus.Delivering)
            throw new BusinessException("Trạng thái \"Đang giao\" được hệ thống tự cập nhật khi tài xế có đơn đang giao.");

        var driver = await _drivers.GetByIdAsync(driverId) ?? throw new BusinessException("Không tìm thấy tài xế.");

        if (status == DriverStatus.Off && driver.ActiveOrderCount > 0)
            throw new BusinessException(
                $"Tài xế còn {driver.ActiveOrderCount} đơn đang xử lý, không thể chuyển sang Nghỉ.");

        await _drivers.UpdateStatusAsync(driverId, status);
    }

    public async Task SetActiveAsync(int driverId, bool isActive)
    {
        SessionContext.Require(Permission.ManageDrivers);

        var driver = await _drivers.GetByIdAsync(driverId) ?? throw new BusinessException("Không tìm thấy tài xế.");

        if (!isActive && driver.ActiveOrderCount > 0)
            throw new BusinessException(
                $"Tài xế còn {driver.ActiveOrderCount} đơn đang xử lý, không thể ngừng hoạt động.");

        await _drivers.SetActiveAsync(driverId, isActive);

        // Đồng bộ khóa/mở tài khoản đăng nhập đi kèm.
        if (driver.UserId.HasValue)
            await _users.SetActiveAsync(driver.UserId.Value, isActive);
    }

    private static void Normalize(Driver d)
    {
        d.FullName = (d.FullName ?? string.Empty).Trim();
        d.Phone = PhoneHelper.Normalize(d.Phone);
        d.LicensePlate = (d.LicensePlate ?? string.Empty).Trim().ToUpperInvariant();
        d.IdCardNumber = string.IsNullOrWhiteSpace(d.IdCardNumber) ? null : d.IdCardNumber.Trim();
        d.VehicleType = string.IsNullOrWhiteSpace(d.VehicleType) ? null : d.VehicleType.Trim();
    }

    private static ValidationBuilder BuildValidation(Driver d) =>
        new ValidationBuilder()
            .Required(nameof(Driver.FullName), d.FullName, "Họ tên tài xế", 100)
            .Phone(nameof(Driver.Phone), d.Phone, "Số điện thoại")
            .Required(nameof(Driver.LicensePlate), d.LicensePlate, "Biển số xe", 20)
            .Check(d.IdCardNumber is null || IdCardPattern.IsMatch(d.IdCardNumber),
                nameof(Driver.IdCardNumber), "Số CCCD/CMND gồm 9-12 chữ số.")
            .MaxLength(nameof(Driver.VehicleType), d.VehicleType, "Loại xe", 50);
}

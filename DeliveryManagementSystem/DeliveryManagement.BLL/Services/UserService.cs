using System.Text.RegularExpressions;
using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Quản lý tài khoản hệ thống (chỉ Admin).</summary>
public class UserService
{
    private static readonly Regex UsernamePattern = new(@"^[A-Za-z0-9_.]{3,50}$", RegexOptions.Compiled);

    private readonly UserRepository _users;

    public UserService(UserRepository? users = null)
    {
        _users = users ?? new UserRepository();
    }

    public Task<List<User>> GetAllAsync(string? keyword = null)
    {
        SessionContext.Require(Permission.ManageUsers);
        return _users.GetAllAsync(keyword);
    }

    public async Task<User> CreateAsync(User user, string? password)
    {
        SessionContext.Require(Permission.ManageUsers);

        user.Username = (user.Username ?? string.Empty).Trim();
        user.FullName = (user.FullName ?? string.Empty).Trim();
        user.Phone = string.IsNullOrWhiteSpace(user.Phone) ? null : PhoneHelper.Normalize(user.Phone);
        user.Email = string.IsNullOrWhiteSpace(user.Email) ? null : user.Email.Trim();

        var strengthError = PasswordHasher.ValidateStrength(password);
        new ValidationBuilder()
            .Check(UsernamePattern.IsMatch(user.Username), nameof(User.Username),
                "Tên đăng nhập gồm 3-50 ký tự: chữ, số, dấu chấm hoặc gạch dưới.")
            .Required(nameof(User.FullName), user.FullName, "Họ tên", 100)
            .Phone(nameof(User.Phone), user.Phone, "Số điện thoại", required: false)
            .Email(nameof(User.Email), user.Email)
            .Check(strengthError is null, "Password", strengthError ?? string.Empty)
            .ThrowIfInvalid();

        if (await _users.UsernameExistsAsync(user.Username))
            throw new ValidationException(nameof(User.Username), "Tên đăng nhập đã tồn tại.");

        user.PasswordSalt = PasswordHasher.GenerateSalt();
        user.PasswordHash = PasswordHasher.Hash(password!, user.PasswordSalt);
        await _users.InsertAsync(user);

        user.PasswordHash = string.Empty;
        user.PasswordSalt = string.Empty;
        return user;
    }

    public async Task UpdateAsync(User user)
    {
        SessionContext.Require(Permission.ManageUsers);

        user.FullName = (user.FullName ?? string.Empty).Trim();
        user.Phone = string.IsNullOrWhiteSpace(user.Phone) ? null : PhoneHelper.Normalize(user.Phone);
        user.Email = string.IsNullOrWhiteSpace(user.Email) ? null : user.Email.Trim();

        new ValidationBuilder()
            .Required(nameof(User.FullName), user.FullName, "Họ tên", 100)
            .Phone(nameof(User.Phone), user.Phone, "Số điện thoại", required: false)
            .Email(nameof(User.Email), user.Email)
            .ThrowIfInvalid();

        if (user.UserId == SessionContext.UserId && !user.IsActive)
            throw new BusinessException("Bạn không thể khóa chính tài khoản đang đăng nhập.");

        if (!await _users.UpdateAsync(user))
            throw new BusinessException("Không tìm thấy tài khoản cần cập nhật.");
    }

    public async Task ResetPasswordAsync(int userId, string? newPassword)
    {
        SessionContext.Require(Permission.ManageUsers);

        var error = PasswordHasher.ValidateStrength(newPassword);
        if (error != null) throw new ValidationException("Password", error);

        var salt = PasswordHasher.GenerateSalt();
        if (!await _users.UpdatePasswordAsync(userId, PasswordHasher.Hash(newPassword!, salt), salt))
            throw new BusinessException("Không tìm thấy tài khoản.");
    }

    public async Task SetActiveAsync(int userId, bool isActive)
    {
        SessionContext.Require(Permission.ManageUsers);

        if (userId == SessionContext.UserId && !isActive)
            throw new BusinessException("Bạn không thể khóa chính tài khoản đang đăng nhập.");

        if (!await _users.SetActiveAsync(userId, isActive))
            throw new BusinessException("Không tìm thấy tài khoản.");
    }
}

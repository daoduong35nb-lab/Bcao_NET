using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>Đăng nhập, đăng xuất, đổi mật khẩu.</summary>
public class AuthService
{
    private sealed class AttemptInfo
    {
        public int Failures;
        public DateTime? LockedUntilUtc;
    }

    private static readonly Dictionary<string, AttemptInfo> Attempts = new(StringComparer.OrdinalIgnoreCase);
    private static readonly object AttemptsLock = new();

    private const string InvalidCredentialsMessage = "Tên đăng nhập hoặc mật khẩu không đúng.";

    private readonly UserRepository _users;

    public AuthService(UserRepository? users = null)
    {
        _users = users ?? new UserRepository();
    }

    public async Task<User> LoginAsync(string? username, string? password)
    {
        username = (username ?? string.Empty).Trim();
        password ??= string.Empty;

        new ValidationBuilder()
            .Check(username.Length > 0, "Username", "Vui lòng nhập tên đăng nhập.")
            .Check(password.Length > 0, "Password", "Vui lòng nhập mật khẩu.")
            .ThrowIfInvalid();

        EnsureNotLocked(username);

        var user = await _users.GetByUsernameAsync(username);

        bool passwordOk;
        if (user is null)
        {
            // Vẫn băm một lần để thời gian phản hồi không tiết lộ tài khoản có tồn tại hay không.
            PasswordHasher.Hash(password, "00000000000000000000000000000000");
            passwordOk = false;
        }
        else
        {
            passwordOk = PasswordHasher.Verify(password, user.PasswordSalt, user.PasswordHash);
        }

        if (!passwordOk)
        {
            RegisterFailure(username);
            throw new BusinessException(InvalidCredentialsMessage);
        }

        if (!user!.IsActive)
            throw new BusinessException("Tài khoản đã bị khóa. Vui lòng liên hệ quản trị viên.");

        ResetFailures(username);
        await _users.UpdateLastLoginAsync(user.UserId);

        // Không giữ hash/salt trong bộ nhớ của phiên đăng nhập.
        user.PasswordHash = string.Empty;
        user.PasswordSalt = string.Empty;
        user.LastLoginAt = DateTime.Now;

        SessionContext.SignIn(user);
        return user;
    }

    public void Logout() => SessionContext.SignOut();

    public async Task ChangePasswordAsync(string? oldPassword, string? newPassword, string? confirmPassword)
    {
        SessionContext.RequireLogin();

        var v = new ValidationBuilder()
            .Check(!string.IsNullOrEmpty(oldPassword), "OldPassword", "Vui lòng nhập mật khẩu hiện tại.");

        var strengthError = PasswordHasher.ValidateStrength(newPassword);
        v.Check(strengthError is null, "NewPassword", strengthError ?? string.Empty)
         .Check(newPassword == confirmPassword, "ConfirmPassword", "Mật khẩu xác nhận không khớp.")
         .Check(newPassword != oldPassword, "NewPassword", "Mật khẩu mới phải khác mật khẩu hiện tại.")
         .ThrowIfInvalid();

        var user = await _users.GetByIdAsync(SessionContext.UserId)
                   ?? throw new BusinessException("Không tìm thấy tài khoản.");

        if (!PasswordHasher.Verify(oldPassword!, user.PasswordSalt, user.PasswordHash))
            throw new ValidationException("OldPassword", "Mật khẩu hiện tại không đúng.");

        var salt = PasswordHasher.GenerateSalt();
        await _users.UpdatePasswordAsync(user.UserId, PasswordHasher.Hash(newPassword!, salt), salt);
    }

    // ------------------------------------------------------------------
    // Khóa tạm khi nhập sai nhiều lần
    // ------------------------------------------------------------------

    private static void EnsureNotLocked(string username)
    {
        lock (AttemptsLock)
        {
            if (Attempts.TryGetValue(username, out var info) &&
                info.LockedUntilUtc is DateTime until && until > DateTime.UtcNow)
            {
                var minutes = Math.Max(1, (int)Math.Ceiling((until - DateTime.UtcNow).TotalMinutes));
                throw new BusinessException(
                    $"Đăng nhập sai quá {BusinessRules.MaxLoginAttempts} lần. Vui lòng thử lại sau {minutes} phút.");
            }
        }
    }

    private static void RegisterFailure(string username)
    {
        lock (AttemptsLock)
        {
            if (!Attempts.TryGetValue(username, out var info))
                Attempts[username] = info = new AttemptInfo();

            // Hết thời gian khóa thì đếm lại từ đầu.
            if (info.LockedUntilUtc is DateTime until && until <= DateTime.UtcNow)
            {
                info.Failures = 0;
                info.LockedUntilUtc = null;
            }

            info.Failures++;
            if (info.Failures >= BusinessRules.MaxLoginAttempts)
                info.LockedUntilUtc = DateTime.UtcNow.AddMinutes(BusinessRules.LockoutMinutes);
        }
    }

    private static void ResetFailures(string username)
    {
        lock (AttemptsLock) { Attempts.Remove(username); }
    }
}

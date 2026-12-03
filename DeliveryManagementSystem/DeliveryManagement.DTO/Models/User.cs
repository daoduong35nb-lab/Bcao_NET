using DeliveryManagement.DTO.Enums;

namespace DeliveryManagement.DTO.Models;

public class User
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    /// <summary>Mã tài xế nếu tài khoản này gắn với một tài xế (vai trò Driver).</summary>
    public int? DriverId { get; set; }

    public string RoleName => Role.ToDisplayName();
}

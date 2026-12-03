namespace DeliveryManagement.DTO.Models;

public class Customer
{
    public int CustomerId { get; set; }
    public string CustomerCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Address { get; set; } = string.Empty;
    public string? Note { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; }

    // Thông tin tổng hợp (chỉ có khi đọc từ CSDL)
    public int OrderCount { get; set; }
    public DateTime? LastOrderAt { get; set; }

    public override string ToString() => $"{FullName} - {Phone}";
}

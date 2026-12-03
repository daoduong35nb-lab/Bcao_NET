using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

public class CustomerService
{
    private readonly CustomerRepository _customers;
    private readonly OrderRepository _orders;

    public CustomerService(CustomerRepository? customers = null, OrderRepository? orders = null)
    {
        _customers = customers ?? new CustomerRepository();
        _orders = orders ?? new OrderRepository();
    }

    public Task<List<Customer>> GetAllAsync(string? keyword = null, bool includeInactive = false)
    {
        SessionContext.Require(Permission.ManageCustomers);
        return _customers.GetAllAsync(keyword, includeInactive);
    }

    /// <summary>Gợi ý nhanh khi tạo đơn (gõ SĐT / tên / mã). Người được tạo đơn đều dùng được.</summary>
    public Task<List<Customer>> SearchQuickAsync(string? keyword, int top = 10)
    {
        SessionContext.RequireAny(Permission.CreateOrder, Permission.ManageCustomers);

        if (string.IsNullOrWhiteSpace(keyword) || keyword.Trim().Length < 2)
            return Task.FromResult(new List<Customer>());

        return _customers.SearchQuickAsync(keyword, Math.Clamp(top, 1, 50));
    }

    public async Task<Customer> GetByIdAsync(int customerId)
    {
        SessionContext.RequireAny(Permission.ManageCustomers, Permission.CreateOrder);
        return await _customers.GetByIdAsync(customerId)
               ?? throw new BusinessException("Không tìm thấy khách hàng.");
    }

    /// <summary>Lịch sử gửi hàng của một khách hàng (mới nhất trước).</summary>
    public Task<List<Order>> GetOrderHistoryAsync(int customerId)
    {
        SessionContext.Require(Permission.ViewOrders);
        return _orders.SearchAsync(new OrderSearchFilter { SenderId = customerId });
    }

    public async Task<Customer> CreateAsync(Customer customer)
    {
        SessionContext.Require(Permission.ManageCustomers);
        Normalize(customer);
        Validate(customer);

        if (await _customers.GetByPhoneAsync(customer.Phone) != null)
            throw new ValidationException(nameof(Customer.Phone), "Số điện thoại này đã có trong danh sách khách hàng.");

        return await _customers.InsertAsync(customer);
    }

    public async Task UpdateAsync(Customer customer)
    {
        SessionContext.Require(Permission.ManageCustomers);
        Normalize(customer);
        Validate(customer);

        var other = await _customers.GetByPhoneAsync(customer.Phone);
        if (other != null && other.CustomerId != customer.CustomerId)
            throw new ValidationException(nameof(Customer.Phone), "Số điện thoại này đã thuộc về khách hàng khác.");

        if (!await _customers.UpdateAsync(customer))
            throw new BusinessException("Không tìm thấy khách hàng cần cập nhật.");
    }

    /// <summary>Ngừng / kích hoạt lại khách hàng (xóa mềm, giữ nguyên lịch sử đơn).</summary>
    public async Task SetActiveAsync(int customerId, bool isActive)
    {
        SessionContext.Require(Permission.ManageCustomers);
        if (!await _customers.SetActiveAsync(customerId, isActive))
            throw new BusinessException("Không tìm thấy khách hàng.");
    }

    private static void Normalize(Customer c)
    {
        c.FullName = (c.FullName ?? string.Empty).Trim();
        c.Phone = PhoneHelper.Normalize(c.Phone);
        c.Address = (c.Address ?? string.Empty).Trim();
        c.Email = string.IsNullOrWhiteSpace(c.Email) ? null : c.Email.Trim();
        c.Note = string.IsNullOrWhiteSpace(c.Note) ? null : c.Note.Trim();
    }

    private static void Validate(Customer c) =>
        new ValidationBuilder()
            .Required(nameof(Customer.FullName), c.FullName, "Tên khách hàng", 100)
            .Phone(nameof(Customer.Phone), c.Phone, "Số điện thoại")
            .Required(nameof(Customer.Address), c.Address, "Địa chỉ", 255)
            .Email(nameof(Customer.Email), c.Email)
            .MaxLength(nameof(Customer.Note), c.Note, "Ghi chú", 255)
            .ThrowIfInvalid();
}

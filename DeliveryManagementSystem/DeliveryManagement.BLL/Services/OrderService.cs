using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.BLL.Validation;
using DeliveryManagement.BLL.Workflow;
using DeliveryManagement.DAL;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Filters;
using DeliveryManagement.DTO.Models;

namespace DeliveryManagement.BLL.Services;

/// <summary>CRUD đơn hàng, tính phí tự động, tìm kiếm / lọc đa điều kiện, xem hành trình.</summary>
public class OrderService
{
    private readonly OrderRepository _orders;
    private readonly LookupRepository _lookup;
    private readonly CustomerRepository _customers;
    private readonly TrackingRepository _tracking;

    public OrderService(
        OrderRepository? orders = null,
        LookupRepository? lookup = null,
        CustomerRepository? customers = null,
        TrackingRepository? tracking = null)
    {
        _orders = orders ?? new OrderRepository();
        _lookup = lookup ?? new LookupRepository();
        _customers = customers ?? new CustomerRepository();
        _tracking = tracking ?? new TrackingRepository();
    }

    // ------------------------------------------------------------------
    // Tính phí (GUI gọi khi người dùng đổi khu vực / loại hàng / khối lượng để xem trước)
    // ------------------------------------------------------------------

    public async Task<decimal> CalculateFeeAsync(int zoneId, int goodsTypeId, decimal weightKg)
    {
        SessionContext.RequireLogin();

        weightKg = Math.Round(weightKg, 2);
        new ValidationBuilder()
            .Check(weightKg > 0 && weightKg <= BusinessRules.MaxWeightKg, nameof(Order.WeightKg),
                $"Khối lượng phải lớn hơn 0 và không quá {BusinessRules.MaxWeightKg:0} kg.")
            .ThrowIfInvalid();

        var rule = await _lookup.GetFeeRuleByZoneAsync(zoneId)
                   ?? throw new BusinessException("Khu vực này chưa có biểu phí vận chuyển.");
        var goods = await _lookup.GetGoodsTypeByIdAsync(goodsTypeId)
                    ?? throw new BusinessException("Loại hàng không hợp lệ.");

        return FeeCalculator.Calculate(rule, goods, weightKg);
    }

    // ------------------------------------------------------------------
    // Truy vấn
    // ------------------------------------------------------------------

    /// <summary>
    /// Tìm kiếm đa điều kiện có phân trang. Tài xế luôn bị giới hạn ở đơn của chính mình,
    /// dù GUI có truyền điều kiện gì.
    /// </summary>
    public async Task<PagedResult<Order>> SearchAsync(OrderSearchFilter filter)
    {
        SessionContext.RequireAny(Permission.ViewOrders, Permission.ViewOwnOrders);

        if (filter.FromDate.HasValue && filter.ToDate.HasValue && filter.FromDate.Value.Date > filter.ToDate.Value.Date)
            throw new ValidationException(nameof(OrderSearchFilter.FromDate), "Ngày bắt đầu không được sau ngày kết thúc.");

        if (!SessionContext.Has(Permission.ViewOrders))
            filter.DriverId = SessionContext.DriverId ?? -1;   // -1: không khớp đơn nào

        filter.PageIndex = Math.Max(1, filter.PageIndex);
        filter.PageSize = Math.Clamp(filter.PageSize, 0, 500);

        var items = await _orders.SearchAsync(filter);
        var total = filter.PageSize > 0 ? await _orders.CountAsync(filter) : items.Count;

        return new PagedResult<Order>(items, total, filter.PageIndex, filter.PageSize);
    }

    public async Task<Order> GetByIdAsync(int orderId)
    {
        SessionContext.RequireAny(Permission.ViewOrders, Permission.ViewOwnOrders);

        var order = await _orders.GetByIdAsync(orderId) ?? throw new BusinessException("Không tìm thấy đơn hàng.");
        OrderAccess.EnsureCanAccess(order);
        return order;
    }

    public async Task<Order> GetByTrackingCodeAsync(string? trackingCode)
    {
        SessionContext.RequireAny(Permission.ViewOrders, Permission.ViewOwnOrders);

        if (string.IsNullOrWhiteSpace(trackingCode))
            throw new ValidationException("TrackingCode", "Vui lòng nhập mã vận đơn.");

        var order = await _orders.GetByTrackingCodeAsync(trackingCode)
                    ?? throw new BusinessException("Không tìm thấy đơn hàng với mã vận đơn này.");
        OrderAccess.EnsureCanAccess(order);
        return order;
    }

    /// <summary>Hành trình đầy đủ của đơn (mới tạo -> hiện tại).</summary>
    public async Task<List<OrderTrackingHistory>> GetTrackingHistoryAsync(int orderId)
    {
        await GetByIdAsync(orderId);   // kiểm tra tồn tại + quyền truy cập
        return await _tracking.GetByOrderIdAsync(orderId);
    }

    // ------------------------------------------------------------------
    // Tạo / sửa
    // ------------------------------------------------------------------

    /// <summary>
    /// Tạo đơn mới. Phí vận chuyển luôn được TÍNH LẠI ở server (bỏ qua giá trị GUI gửi lên).
    /// Nếu người gửi chưa chọn từ danh bạ: gắn với khách hàng có cùng SĐT, hoặc tự thêm khách hàng mới.
    /// </summary>
    public async Task<Order> CreateAsync(Order order, bool autoLinkCustomer = true)
    {
        SessionContext.Require(Permission.CreateOrder);

        await PrepareAndValidateAsync(order);

        order.CreatedBy = SessionContext.UserId;
        order.Status = OrderStatus.Pending;
        order.DriverId = null;

        if (autoLinkCustomer && order.SenderId is null)
            order.SenderId = await ResolveSenderAsync(order);

        return await _orders.CreateAsync(order);
    }

    /// <summary>Sửa đơn: chỉ khi đơn còn "Chờ xác nhận" hoặc "Đã gán tài xế".</summary>
    public async Task<Order> UpdateAsync(Order order)
    {
        SessionContext.Require(Permission.EditOrder);

        var existing = await _orders.GetByIdAsync(order.OrderId)
                       ?? throw new BusinessException("Không tìm thấy đơn hàng.");

        if (existing.Status is not (OrderStatus.Pending or OrderStatus.Assigned))
            throw new BusinessException(
                $"Đơn đang ở trạng thái \"{existing.StatusName}\" nên không thể chỉnh sửa.");

        await PrepareAndValidateAsync(order);
        order.SenderId ??= existing.SenderId;

        if (!await _orders.UpdateAsync(order))
            throw new BusinessException(
                "Không thể lưu: đơn hàng vừa được người khác cập nhật trạng thái. Vui lòng tải lại.");

        return await _orders.GetByIdAsync(order.OrderId) ?? order;
    }

    // ------------------------------------------------------------------
    // Hỗ trợ
    // ------------------------------------------------------------------

    private async Task PrepareAndValidateAsync(Order o)
    {
        o.SenderName = (o.SenderName ?? string.Empty).Trim();
        o.SenderPhone = PhoneHelper.Normalize(o.SenderPhone);
        o.SenderAddress = (o.SenderAddress ?? string.Empty).Trim();
        o.ReceiverName = (o.ReceiverName ?? string.Empty).Trim();
        o.ReceiverPhone = PhoneHelper.Normalize(o.ReceiverPhone);
        o.ReceiverAddress = (o.ReceiverAddress ?? string.Empty).Trim();
        o.Note = string.IsNullOrWhiteSpace(o.Note) ? null : o.Note.Trim();
        o.WeightKg = Math.Round(o.WeightKg, 2);
        o.CodAmount = Math.Round(o.CodAmount, 0);

        var v = new ValidationBuilder()
            .Required(nameof(Order.SenderName), o.SenderName, "Tên người gửi", 100)
            .Phone(nameof(Order.SenderPhone), o.SenderPhone, "SĐT người gửi")
            .Required(nameof(Order.SenderAddress), o.SenderAddress, "Địa chỉ người gửi", 255)
            .Required(nameof(Order.ReceiverName), o.ReceiverName, "Tên người nhận", 100)
            .Phone(nameof(Order.ReceiverPhone), o.ReceiverPhone, "SĐT người nhận")
            .Required(nameof(Order.ReceiverAddress), o.ReceiverAddress, "Địa chỉ người nhận", 255)
            .Check(o.WeightKg > 0 && o.WeightKg <= BusinessRules.MaxWeightKg, nameof(Order.WeightKg),
                $"Khối lượng phải lớn hơn 0 và không quá {BusinessRules.MaxWeightKg:0} kg.")
            .Check(o.CodAmount >= 0 && o.CodAmount <= BusinessRules.MaxCodAmount, nameof(Order.CodAmount),
                $"Tiền thu hộ (COD) phải từ 0 đến {BusinessRules.MaxCodAmount:N0} đ.")
            .MaxLength(nameof(Order.Note), o.Note, "Ghi chú", 500);

        var zone = (await _lookup.GetZonesAsync()).FirstOrDefault(z => z.ZoneId == o.ZoneId);
        var goods = await _lookup.GetGoodsTypeByIdAsync(o.GoodsTypeId);
        ShippingFeeRule? rule = zone is null ? null : await _lookup.GetFeeRuleByZoneAsync(o.ZoneId);

        v.Check(zone != null, nameof(Order.ZoneId), "Vui lòng chọn khu vực giao hàng.")
         .Check(goods != null, nameof(Order.GoodsTypeId), "Vui lòng chọn loại hàng.")
         .Check(zone == null || rule != null, nameof(Order.ZoneId), "Khu vực này chưa có biểu phí vận chuyển.")
         .ThrowIfInvalid();

        o.ShippingFee = FeeCalculator.Calculate(rule!, goods!, o.WeightKg);
    }

    private async Task<int?> ResolveSenderAsync(Order o)
    {
        var existing = await _customers.GetByPhoneAsync(o.SenderPhone);
        if (existing != null) return existing.CustomerId;

        try
        {
            var created = await _customers.InsertAsync(new Customer
            {
                FullName = o.SenderName,
                Phone = o.SenderPhone,
                Address = o.SenderAddress
            });
            return created.CustomerId;
        }
        catch (DataAccessException)
        {
            return null;   // không để việc lưu danh bạ làm hỏng việc tạo đơn
        }
    }
}

using DeliveryManagement.BLL.Exceptions;
using DeliveryManagement.BLL.Security;
using DeliveryManagement.DAL.Repositories;
using DeliveryManagement.DTO.Enums;
using DeliveryManagement.DTO.Models;
using DeliveryManagement.DTO.Reports;

namespace DeliveryManagement.BLL.Services;

/// <summary>Đối soát tiền thu hộ (COD): tài xế thu - nộp lại công ty.</summary>
public class CodService
{
    private readonly CodRepository _cod;

    public CodService(CodRepository? cod = null)
    {
        _cod = cod ?? new CodRepository();
    }

    /// <summary>Danh sách khoản COD. Tài xế chỉ thấy khoản của chính mình.</summary>
    public Task<List<CodCollection>> GetCollectionsAsync(
        int? driverId = null, CodStatus? status = null, DateTime? fromDate = null, DateTime? toDate = null)
    {
        SessionContext.RequireAny(Permission.ViewCodReport, Permission.ViewOwnCod);
        ValidateRange(fromDate, toDate);

        if (!SessionContext.Has(Permission.ViewCodReport))
            driverId = SessionContext.DriverId ?? -1;

        return _cod.GetAsync(driverId, status, fromDate, toDate);
    }

    /// <summary>Bảng đối soát theo tài xế: đã thu / đã nộp / đang giữ.</summary>
    public Task<List<CodSummaryRow>> GetSummaryAsync(DateTime? fromDate = null, DateTime? toDate = null)
    {
        SessionContext.Require(Permission.ViewCodReport);
        ValidateRange(fromDate, toDate);
        return _cod.GetSummaryByDriverAsync(fromDate, toDate);
    }

    /// <summary>Xác nhận đã nhận tiền COD từ tài xế cho các khoản được chọn. Trả về số khoản đã xác nhận.</summary>
    public async Task<int> ConfirmSubmissionAsync(IEnumerable<int> codIds, string? note = null)
    {
        SessionContext.Require(Permission.ConfirmCodSubmission);

        note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        if (note is { Length: > 255 })
            throw new ValidationException("Note", "Ghi chú tối đa 255 ký tự.");

        var ids = codIds?.Distinct().ToList() ?? new List<int>();
        if (ids.Count == 0)
            throw new BusinessException("Vui lòng chọn ít nhất một khoản COD để xác nhận.");

        var updated = await _cod.MarkSubmittedAsync(ids, SessionContext.UserId, note);

        if (updated == 0)
            throw new BusinessException("Các khoản đã chọn đều đã được xác nhận nộp trước đó.");

        return updated;
    }

    private static void ValidateRange(DateTime? from, DateTime? to)
    {
        if (from.HasValue && to.HasValue && from.Value.Date > to.Value.Date)
            throw new ValidationException("FromDate", "Ngày bắt đầu không được sau ngày kết thúc.");
    }
}

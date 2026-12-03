namespace DeliveryManagement.DTO.Enums;

public enum CodStatus : byte
{
    Holding = 0,    // Tài xế đang giữ, chưa nộp
    Submitted = 1   // Đã nộp lại công ty
}

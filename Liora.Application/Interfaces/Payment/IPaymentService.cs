using Liora.Application.DTOs.Payment;

namespace Liora.Application.Interfaces.Payment
{
    public interface IPaymentService
    {
        Task<PaymentResponseDto> InitiatePaymentAsync(
            int userId,
            InitiatePaymentDto dto);

        Task<PaymentResponseDto> VerifyPaymentAsync(
            int userId,
            VerifyPaymentDto dto);

        Task<List<PaymentResponseDto>> GetPaymentHistoryAsync(
            int userId,
            int orderId);
    }
}
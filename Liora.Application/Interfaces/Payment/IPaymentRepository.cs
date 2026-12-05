using PaymentEntity = Liora.Domain.Entities.Payment;

namespace Liora.Application.Interfaces.Payment
{
    public interface IPaymentRepository
    {
        Task<PaymentEntity> CreatePaymentAsync(PaymentEntity payment);

        Task<PaymentEntity?> GetPaymentByRazorpayOrderIdAsync(
            string razorpayOrderId);

        Task<List<PaymentEntity>> GetPaymentsByOrderIdAsync(int orderId);

        Task UpdatePaymentAsync(PaymentEntity payment);
    }
}

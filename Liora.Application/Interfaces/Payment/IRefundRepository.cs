using System.Threading.Tasks;
using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Payment
{
    public interface IRefundRepository
    {
        Task<Refund?> GetByPaymentIdAsync(int paymentId);

        Task<Refund?> GetByRazorpayRefundIdAsync(
            string refundId);

        Task CreateRefundAsync(Refund refund);

        Task UpdateRefundAsync(Refund refund);
    }
}
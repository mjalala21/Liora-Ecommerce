using Liora.Application.Interfaces.Payment;
using Liora.Domain.Entities;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Liora.Infrastructure.Repositories.Payment
{
    public class RefundRepository : IRefundRepository
    {
        private readonly LioraDbContext _context;

        public RefundRepository(LioraDbContext context)
        {
            _context = context;
        }

        public async Task<Refund?> GetByPaymentIdAsync(int paymentId)
        {
            return await _context.Refunds
                .FirstOrDefaultAsync(r => r.PaymentId == paymentId);
        }

        public async Task<Refund?> GetByRazorpayRefundIdAsync(
            string refundId)
        {
            return await _context.Refunds
                .Include(r => r.Payment)
                    .ThenInclude(p => p.Order)
                        .ThenInclude(o => o.OrderItems)
                            .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(r =>
                    r.RazorpayRefundId == refundId);
        }

        public async Task CreateRefundAsync(Refund refund)
        {
            await _context.Refunds.AddAsync(refund);

            await _context.SaveChangesAsync();
        }

        public async Task UpdateRefundAsync(Refund refund)
        {
            // The related Payment, Order and Product entities
            // are already tracked when loaded by the repository.

            _context.Entry(refund).State = EntityState.Modified;

            await _context.SaveChangesAsync();
        }
    }
}
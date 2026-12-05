using Liora.Application.Interfaces.Payment;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using PaymentEntity = Liora.Domain.Entities.Payment;

namespace Liora.Infrastructure.Repositories.Payment
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly LioraDbContext _context;

        public PaymentRepository(LioraDbContext context)
        {
            _context = context;
        }

        public async Task<PaymentEntity> CreatePaymentAsync(
            PaymentEntity payment)
        {
            await _context.Payments.AddAsync(payment);
            await _context.SaveChangesAsync();

            return payment;
        }

        public async Task<PaymentEntity?> GetPaymentByRazorpayOrderIdAsync(
            string razorpayOrderId)
        {
            return await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.RazorpayOrderId == razorpayOrderId);
        }

        public async Task<List<PaymentEntity>> GetPaymentsByOrderIdAsync(
            int orderId)
        {
            return await _context.Payments
                .Where(p => p.OrderId == orderId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task UpdatePaymentAsync(PaymentEntity payment)
        {
            _context.Payments.Update(payment);
            await _context.SaveChangesAsync();
        }
    }
} 

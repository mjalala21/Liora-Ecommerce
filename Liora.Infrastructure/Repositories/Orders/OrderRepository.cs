using Liora.Application.Interfaces.Orders;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using OrderEntity = Liora.Domain.Entities.Order;

namespace Liora.Infrastructure.Repositories.Orders
{
    public class OrderRepository : IOrderRepository
    {
        private readonly LioraDbContext _context;

        public OrderRepository(LioraDbContext context)
        {
            _context = context;
        }

        // Create a new order
        public async Task<OrderEntity> CreateOrderAsync(OrderEntity order)
        {
            await _context.Orders.AddAsync(order);

            await _context.SaveChangesAsync();

            return order;
        }

        // Get all orders belonging to a user
        public async Task<List<OrderEntity>> GetOrdersByUserIdAsync(int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                .Where(o => o.UserId == userId)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }

        // Get a specific order belonging to a user
        //public async Task<OrderEntity?> GetOrderByIdAsync(int orderId, int userId)
        //{
        //    return await _context.Orders
        //        .Include(o => o.OrderItems)
        //        .FirstOrDefaultAsync(o =>
        //            o.Id == orderId && o.UserId == userId);
        //}
        public async Task<OrderEntity?> GetOrderByIdAsync(int orderId, int userId)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .FirstOrDefaultAsync(o =>
                    o.Id == orderId && o.UserId == userId);
        }
        public async Task UpdateOrderAsync(OrderEntity order)
        {
            _context.Orders.Update(order);
            await _context.SaveChangesAsync();
        }
    }
}
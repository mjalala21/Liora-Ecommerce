using Liora.Application.DTOs.Orders;
using Liora.Application.Interfaces.Orders;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using OrderEntity = Liora.Domain.Entities.Order;
using Liora.Application.DTOs.Common;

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

        // Get all orders for Admin
        public async Task<List<OrderEntity>> GetAllOrdersForAdminAsync()
        {
            return await _context.Orders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Include(o => o.Payments)
                .ThenInclude(p => p.Refund)
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync();
        }
        // Get individual order for Admin
        // Get individual order for Admin
        public async Task<OrderEntity?> GetOrderByIdForAdminAsync(int orderId)
        {
            return await _context.Orders
                .AsSplitQuery()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Include(o => o.Payments)
                    .ThenInclude(p => p.Refund)
                .FirstOrDefaultAsync(o => o.Id == orderId);
        }

        // Search and filter orders for Admin
        // Search, filter and paginate orders for Admin
        public async Task<PagedResult<OrderEntity>> SearchAndFilterOrdersForAdminAsync(
            AdminOrderFilterDto filter)
        {
            var query = _context.Orders
                .AsNoTracking()
                .AsSplitQuery()
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                .Include(o => o.Payments)
                    .ThenInclude(p => p.Refund)
                .AsQueryable();

            // Search by Order ID, customer name or email
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.Trim();

                if (int.TryParse(searchTerm, out int orderId))
                {
                    query = query.Where(o =>
                        o.Id == orderId ||
                        o.User.FullName.Contains(searchTerm) ||
                        o.User.Email.Contains(searchTerm));
                }
                else
                {
                    query = query.Where(o =>
                        o.User.FullName.Contains(searchTerm) ||
                        o.User.Email.Contains(searchTerm));
                }
            }

            // Filter by order status
            if (filter.Status.HasValue)
            {
                query = query.Where(o =>
                    o.Status == filter.Status.Value);
            }

            // Filter from date (inclusive)
            if (filter.FromDate.HasValue)
            {
                var fromDate = filter.FromDate.Value.Date;

                query = query.Where(o => o.OrderDate >= fromDate);
            }

            // Filter to date (inclusive)
            if (filter.ToDate.HasValue)
            {
                var toDate = filter.ToDate.Value.Date.AddDays(1);

                query = query.Where(o => o.OrderDate < toDate);
            }

            // Get total number of matching orders before pagination
            var totalCount = await query.CountAsync();

            // Calculate records to skip
            var skip = (filter.PageNumber - 1) * filter.PageSize;

            // Retrieve only the requested page
            var orders = await query
                .OrderByDescending(o => o.OrderDate)
                .Skip(skip)
                .Take(filter.PageSize)
                .ToListAsync();

            // Return paginated result
            return new PagedResult<OrderEntity>
            {
                Items = orders,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
using Liora.Application.DTOs.Dashboard;
using Liora.Application.Interfaces.Dashboard;
using Liora.Domain.Entities;
using Liora.Domain.Enums;
using Liora.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Liora.Application.Models.Dashboard;
namespace Liora.Infrastructure.Repositories.Dashboard
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly LioraDbContext _context;

        public DashboardRepository(LioraDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            var totalCustomers = await _context.Users
                .CountAsync(u =>
                    u.Role == "Customer" &&
                    u.Status != UserStatus.Deleted);

            var totalProducts = await _context.Products
                .CountAsync();

            var totalOrders = await _context.Orders
                .CountAsync();

            var totalRevenue = await _context.Payments
                .Where(p => p.Status == PaymentStatus.Successful)
                .SumAsync(p => (decimal?)p.Amount) ?? 0m;

            var pendingOrders = await _context.Orders
                .CountAsync(o => o.Status == OrderStatus.Pending);

            return new DashboardSummaryDto
            {
                TotalCustomers = totalCustomers,
                TotalProducts = totalProducts,
                TotalOrders = totalOrders,
                TotalRevenue = totalRevenue,
                PendingOrders = pendingOrders
            };
        }
        public async Task<List<Order>> GetRecentOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .OrderByDescending(o => o.OrderDate)
                .ThenByDescending(o => o.Id)
                .Take(5)
                .ToListAsync();
        }

        public async Task<List<MonthlySalesData>> GetMonthlySalesAsync(
    DateTime startDate,
    DateTime endDate)
        {
            return await _context.Payments
                .Where(p =>
                    p.Status == PaymentStatus.Successful &&
                    p.PaidAt.HasValue &&
                    p.PaidAt.Value >= startDate &&
                    p.PaidAt.Value < endDate)
                .GroupBy(p => new
                {
                    Year = p.PaidAt!.Value.Year,
                    Month = p.PaidAt!.Value.Month
                })
                .Select(g => new MonthlySalesData
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalRevenue = g.Sum(p => p.Amount)
                })
                .OrderBy(x => x.Year)
                .ThenBy(x => x.Month)
                .ToListAsync();
        }

        public async Task<List<TopSellingProductData>> GetTopSellingProductsAsync()
        {
            return await _context.OrderItems
                .Where(item =>
                    item.Order.Status != OrderStatus.Cancelled &&
                    _context.Payments.Any(payment =>
                        payment.OrderId == item.OrderId &&
                        payment.Status == PaymentStatus.Successful
                    ))
                .GroupBy(item => new
                {
                    item.ProductId,
                    item.Product.Name,
                    item.Product.Image
                })
                .Select(group => new TopSellingProductData
                {
                    ProductId = group.Key.ProductId,
                    ProductName = group.Key.Name,
                    ProductImage = group.Key.Image,
                    TotalQuantitySold = group.Sum(item => item.Quantity),
                    TotalRevenue = group.Sum(item => item.LineTotal)
                })
                .OrderByDescending(product => product.TotalQuantitySold)
                .ThenBy(product => product.ProductId)
                .Take(5)
                .ToListAsync();
        } 
    }
}
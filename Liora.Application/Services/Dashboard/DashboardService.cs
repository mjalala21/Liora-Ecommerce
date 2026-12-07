using Liora.Application.DTOs.Dashboard;
using Liora.Application.Interfaces.Dashboard;

namespace Liora.Infrastructure.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;

        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
        {
            return await _dashboardRepository.GetDashboardSummaryAsync();
        }
        public async Task<List<RecentOrderDto>> GetRecentOrdersAsync()
        {
            var orders = await _dashboardRepository.GetRecentOrdersAsync();

            return orders.Select(o => new RecentOrderDto
            {
                OrderId = o.Id,
                CustomerName = o.User.FullName,
                OrderDate = o.OrderDate,
                TotalAmount = o.TotalAmount,
                Status = o.Status.ToString()
            }).ToList();
        }
        public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync()
        {
            // Get the first day of the current month
            var currentMonth = new DateTime(
                DateTime.UtcNow.Year,
                DateTime.UtcNow.Month,
                1
            );

            // Calculate the last six calendar months
            var startDate = currentMonth.AddMonths(-5);
            var endDate = currentMonth.AddMonths(1);

            // Get monthly sales data from Repository
            var monthlySales = await _dashboardRepository
                .GetMonthlySalesAsync(startDate, endDate);

            var response = new List<MonthlySalesDto>();

            // Create entries for all six months
            for (int i = 0; i < 6; i++)
            {
                var month = startDate.AddMonths(i);

                var sales = monthlySales.FirstOrDefault(x =>
                    x.Year == month.Year &&
                    x.Month == month.Month
                );

                response.Add(new MonthlySalesDto
                {
                    Year = month.Year,
                    Month = month.Month,
                    MonthName = month.ToString("MMM"),
                    TotalRevenue = sales?.TotalRevenue ?? 0m
                });
            }

            return response;
        }

        public async Task<List<TopSellingProductDto>> GetTopSellingProductsAsync()
        {
            var products = await _dashboardRepository.GetTopSellingProductsAsync();

            var response = products.Select(product => new TopSellingProductDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                ProductImage = product.ProductImage,
                TotalQuantitySold = product.TotalQuantitySold,
                TotalRevenue = product.TotalRevenue
            }).ToList();

            return response;
        }   

    }
} 

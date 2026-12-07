using Liora.Application.DTOs.Dashboard;
using Liora.Application.Models.Dashboard;
using Liora.Domain.Entities;

namespace Liora.Application.Interfaces.Dashboard
{
    public interface IDashboardRepository
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
        Task<List<Order>> GetRecentOrdersAsync();
        Task<List<MonthlySalesData>> GetMonthlySalesAsync(
    DateTime startDate,
    DateTime endDate);
        Task<List<TopSellingProductData>> GetTopSellingProductsAsync();
    }
}

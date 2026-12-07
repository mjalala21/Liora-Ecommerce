using Liora.Application.DTOs.Dashboard;

namespace Liora.Application.Interfaces.Dashboard
{
    public interface IDashboardService
    {
        Task<DashboardSummaryDto> GetDashboardSummaryAsync();
        Task<List<RecentOrderDto>> GetRecentOrdersAsync();
        Task<List<MonthlySalesDto>> GetMonthlySalesAsync();
        Task<List<TopSellingProductDto>> GetTopSellingProductsAsync();
    }
}   
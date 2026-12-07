namespace Liora.Application.DTOs.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalCustomers { get; set; }

        public int TotalProducts { get; set; }

        public int TotalOrders { get; set; }

        public decimal TotalRevenue { get; set; }

        public int PendingOrders { get; set; }
    }
} 

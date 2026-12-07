namespace Liora.Application.DTOs.Dashboard
{
    public class MonthlySalesDto
    {
        public int Year { get; set; }

        public int Month { get; set; }

        public string MonthName { get; set; } = string.Empty;

        public decimal TotalRevenue { get; set; }
    }
}
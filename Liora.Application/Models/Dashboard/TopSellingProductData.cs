namespace Liora.Application.Models.Dashboard
{
    public class TopSellingProductData
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public string ProductImage { get; set; } = string.Empty;

        public int TotalQuantitySold { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}

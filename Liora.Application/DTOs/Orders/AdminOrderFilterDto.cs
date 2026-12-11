using Liora.Domain.Enums;

namespace Liora.Application.DTOs.Orders
{
    public class AdminOrderFilterDto
    {
        public string? SearchTerm { get; set; }

        public OrderStatus? Status { get; set; }

        public DateTime? FromDate { get; set; }

        public DateTime? ToDate { get; set; }

        // Pagination
        public int PageNumber { get; set; } = 1;

        public int PageSize { get; set; } = 10;
    }
}

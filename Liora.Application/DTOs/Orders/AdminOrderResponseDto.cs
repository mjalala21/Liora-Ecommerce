using Liora.Domain.Enums;

namespace Liora.Application.DTOs.Orders
{
    public class AdminOrderResponseDto
    {
        public int Id { get; set; }

        // Customer information
        public int UserId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public string CustomerEmail { get; set; } = string.Empty;

        // Order information
        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime OrderDate { get; set; }

        // Delivery address
        public string FullName { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string AddressLine { get; set; } = string.Empty;

        public string City { get; set; } = string.Empty;

        public string State { get; set; } = string.Empty;

        public string PostalCode { get; set; } = string.Empty;

        public string Country { get; set; } = string.Empty;

        // Ordered products
        public List<OrderItemResponseDto> Items { get; set; }
            = new List<OrderItemResponseDto>();

        // Payment information
        public List<AdminPaymentResponseDto> Payments { get; set; }
            = new List<AdminPaymentResponseDto>();
    }
}
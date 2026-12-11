using Liora.Domain.Enums;

namespace Liora.Application.DTOs.Orders
{
    public class AdminPaymentResponseDto
    {
        public int Id { get; set; }

        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; }

        public string PaymentMethod { get; set; } = string.Empty;

        public string? RazorpayOrderId { get; set; }

        public string? RazorpayPaymentId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? PaidAt { get; set; }
    }
}
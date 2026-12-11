using Liora.Domain.Enums;

namespace Liora.Domain.Entities
{
    public class Payment
    {
        public int Id { get; set; }

        public int OrderId { get; set; }
        public Order Order { get; set; } = null!;

        public decimal Amount { get; set; }

        public PaymentStatus Status { get; set; }
            = PaymentStatus.Pending;

        public string PaymentMethod { get; set; } = "Razorpay";

        public string? RazorpayOrderId { get; set; }

        public string? RazorpayPaymentId { get; set; }

        public string? RazorpaySignature { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? PaidAt { get; set; }
        public Refund? Refund { get; set; }
    }
}

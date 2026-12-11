using Liora.Domain.Enums;

namespace Liora.Domain.Entities
{
    public class Refund
    {
        public int Id { get; set; }

        public int PaymentId { get; set; }

        public Payment Payment { get; set; } = null!;

        public string? RazorpayRefundId { get; set; }

        public string IdempotencyKey { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public RefundStatus Status { get; set; }
            = RefundStatus.Pending;

        public string Reason { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? ProcessedAt { get; set; }
    }
}
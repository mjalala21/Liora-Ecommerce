using Liora.Application.DTOs.Payment;

namespace Liora.Application.Interfaces.Payment
{
    public interface IRazorpayService
    {
        string KeyId { get; }

        Task<string> CreateOrderAsync(
            decimal amount,
            string receipt);

        bool VerifyPaymentSignature(
            string razorpayOrderId,
            string razorpayPaymentId,
            string razorpaySignature);

        // Create full refund
        Task<RazorpayRefundResultDto> CreateFullRefundAsync(
            string razorpayPaymentId,
            decimal amount,
            string idempotencyKey,
            string reason);

        // Verify Razorpay webhook signature
        bool VerifyWebhookSignature(
            string rawBody,
            string signature);
    }
}

using Liora.Application.DTOs.Payment;
using Liora.Application.Interfaces.Payment;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Liora.Infrastructure.Payment
{
    public class RazorpayService : IRazorpayService
    {
        private readonly RazorpaySettings _settings;

        public RazorpayService(IOptions<RazorpaySettings> options)
        {
            _settings = options.Value;
        }

        public string KeyId => _settings.KeyId;

        // CREATE RAZORPAY ORDER
        public Task<string> CreateOrderAsync(
            decimal amount,
            string receipt)
        {
            var client = new RazorpayClient(
                _settings.KeyId,
                _settings.KeySecret);

            var amountInPaise = Convert.ToInt64(
                decimal.Round(
                    amount * 100,
                    0,
                    MidpointRounding.AwayFromZero));

            Dictionary<string, object> orderRequest = new()
    {
        { "amount", amountInPaise },
        { "currency", "INR" },
        { "receipt", receipt }
    };

            var order = client.Order.Create(orderRequest);

            string razorpayOrderId =
                Convert.ToString(order["id"])!;

            return Task.FromResult(razorpayOrderId);
        }
        // VERIFY PAYMENT SIGNATURE
        public bool VerifyPaymentSignature(
            string razorpayOrderId,
            string razorpayPaymentId,
            string razorpaySignature)
        {
            try
            {
                string payload =
                    $"{razorpayOrderId}|{razorpayPaymentId}";

                using var hmac = new HMACSHA256(
                    Encoding.UTF8.GetBytes(_settings.KeySecret));

                byte[] hash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(payload));

                string generatedSignature =
                    Convert.ToHexString(hash).ToLowerInvariant();

                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(generatedSignature),
                    Encoding.UTF8.GetBytes(
                        razorpaySignature.ToLowerInvariant()));
            }
            catch
            {
                return false;
            }
        }

     
        // CREATE FULL REFUND
        public Task<RazorpayRefundResultDto> CreateFullRefundAsync(
            string razorpayPaymentId,
            decimal amount,
            string idempotencyKey,
            string reason)
        {
            var client = new RazorpayClient(
                _settings.KeyId,
                _settings.KeySecret);

            client.addHeader(
                "X-Refund-Idempotency",
                idempotencyKey);

            var payment = client.Payment.Fetch(razorpayPaymentId);

            var paymentStatus = Convert.ToString(payment["status"]);

            if (!string.Equals(
                paymentStatus,
                "captured",
                StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Razorpay payment is not captured. Refund cannot be initiated.");
            }

            var amountInPaise = Convert.ToInt64(
                decimal.Round(
                    amount * 100,
                    0,
                    MidpointRounding.AwayFromZero));

            Dictionary<string, object> notes = new()
    {
        { "reason", reason }
    };

            Dictionary<string, object> refundRequest = new()
    {
        { "amount", amountInPaise },
        { "speed", "normal" },
        { "notes", notes }
    };

            var refund = payment.Refund(refundRequest);

            var result = new RazorpayRefundResultDto
            {
                RefundId = Convert.ToString(refund["id"])!,

                Status = (
                    Convert.ToString(refund["status"]) ?? "pending"
                ).ToLowerInvariant()
            };

            return Task.FromResult(result);
        }

        // VERIFY RAZORPAY WEBHOOK SIGNATURE
        public bool VerifyWebhookSignature(
            string rawBody,
            string signature)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(
                    _settings.WebhookSecret))
                {
                    return false;
                }

                using var hmac = new HMACSHA256(
                    Encoding.UTF8.GetBytes(
                        _settings.WebhookSecret));

                byte[] generatedHash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(rawBody));

                byte[] receivedHash =
                    Convert.FromHexString(signature);

                return CryptographicOperations.FixedTimeEquals(
                    generatedHash,
                    receivedHash);
            }
            catch
            {
                return false;
            }
        }
    }
}

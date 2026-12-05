using Liora.Application.Interfaces.Payment;
using Microsoft.Extensions.Options;
using Razorpay.Api;
using System.Security.Cryptography;
using System.Text;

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

        public Task<string> CreateOrderAsync(
            decimal amount,
            string receipt)
        {
            return Task.Run<string>(() =>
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

                string razorpayOrderId = Convert.ToString(order["id"])!;

                return razorpayOrderId;
            });
        }


        public bool VerifyPaymentSignature(
      string razorpayOrderId,
      string razorpayPaymentId,
      string razorpaySignature)
        {
            try
            {
                string payload = $"{razorpayOrderId}|{razorpayPaymentId}";

                using var hmac = new HMACSHA256(
                    Encoding.UTF8.GetBytes(_settings.KeySecret));

                byte[] hash = hmac.ComputeHash(
                    Encoding.UTF8.GetBytes(payload));

                string generatedSignature =
                    Convert.ToHexString(hash).ToLowerInvariant();

                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(generatedSignature),
                    Encoding.UTF8.GetBytes(razorpaySignature.ToLowerInvariant()));
            }
            catch
            {
                return false;
            }
        }
    }
}
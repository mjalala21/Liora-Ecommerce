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
    }
}

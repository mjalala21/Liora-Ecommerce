using Liora.Application.DTOs.Payment;
using Liora.Application.Interfaces;
using Liora.Application.Interfaces.Orders;
using Liora.Application.Interfaces.Payment;
using Liora.Domain.Enums;
using PaymentEntity = Liora.Domain.Entities.Payment;

namespace Liora.Application.Services.Payment
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IRazorpayService _razorpayService;
        private readonly IOrderRepository _orderRepository;
        private readonly ITransactionManager _transactionManager;

        public PaymentService(
            IPaymentRepository paymentRepository,
            IRazorpayService razorpayService,
            IOrderRepository orderRepository,
            ITransactionManager transactionManager)
        {
            _paymentRepository = paymentRepository;
            _razorpayService = razorpayService;
            _orderRepository = orderRepository;
            _transactionManager = transactionManager;
        }

        public async Task<PaymentResponseDto> InitiatePaymentAsync(
            int userId,
            InitiatePaymentDto dto)
        {
            var order = await _orderRepository.GetOrderByIdAsync(
                dto.OrderId, userId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (order.Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Payment cannot be initiated for this order.");

            var previousPayments =
                await _paymentRepository.GetPaymentsByOrderIdAsync(order.Id);

            if (previousPayments.Any(p =>
                p.Status == PaymentStatus.Successful))
            {
                throw new InvalidOperationException(
                    "This order has already been paid.");
            }

            var receipt = $"L{order.Id}_{Guid.NewGuid():N}";

            var razorpayOrderId =
                await _razorpayService.CreateOrderAsync(
                    order.TotalAmount, receipt);

            var payment = new PaymentEntity
            {
                OrderId = order.Id,
                Amount = order.TotalAmount,
                Status = PaymentStatus.Pending,
                PaymentMethod = "Razorpay",
                RazorpayOrderId = razorpayOrderId
            };

            await _paymentRepository.CreatePaymentAsync(payment);

            var response = MapToDto(payment);
            response.RazorpayKeyId = _razorpayService.KeyId;

            return response;
        }

        public async Task<PaymentResponseDto> VerifyPaymentAsync(
            int userId,
            VerifyPaymentDto dto)
        {
            var payment =
                await _paymentRepository.GetPaymentByRazorpayOrderIdAsync(
                    dto.RazorpayOrderId);

            if (payment == null)
                throw new KeyNotFoundException("Payment not found.");

            if (payment.Status == PaymentStatus.Successful)
                throw new InvalidOperationException(
                    "Payment has already been verified.");

            var order = await _orderRepository.GetOrderByIdAsync(
                payment.OrderId, userId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            if (payment.Status != PaymentStatus.Pending)
                throw new InvalidOperationException(
                    "This payment attempt is no longer pending.");

            bool isValid = _razorpayService.VerifyPaymentSignature(
                dto.RazorpayOrderId,
                dto.RazorpayPaymentId,
                dto.RazorpaySignature);

            if (!isValid)
                throw new InvalidOperationException(
                    "Payment verification failed.");
            await _transactionManager.BeginTransactionAsync();

            try
            {
                payment.RazorpayPaymentId = dto.RazorpayPaymentId;
                payment.RazorpaySignature = dto.RazorpaySignature;
                payment.Status = PaymentStatus.Successful;
                payment.PaidAt = DateTime.UtcNow;

                order.Status = OrderStatus.Confirmed;

                await _paymentRepository.UpdatePaymentAsync(payment);
                await _orderRepository.UpdateOrderAsync(order);

                await _transactionManager.CommitTransactionAsync();

                return MapToDto(payment);
            }
            catch
            {
                await _transactionManager.RollbackTransactionAsync();
                throw;
            }
        }

        public async Task<List<PaymentResponseDto>> GetPaymentHistoryAsync(
            int userId,
            int orderId)
        {
            var order = await _orderRepository.GetOrderByIdAsync(
                orderId, userId);

            if (order == null)
                throw new KeyNotFoundException("Order not found.");

            var payments =
                await _paymentRepository.GetPaymentsByOrderIdAsync(orderId);

            return payments.Select(MapToDto).ToList();
        }

        private static PaymentResponseDto MapToDto(PaymentEntity payment)
        {
            return new PaymentResponseDto
            {
                Id = payment.Id,
                OrderId = payment.OrderId,
                Amount = payment.Amount,
                Status = payment.Status,
                PaymentMethod = payment.PaymentMethod,
                RazorpayOrderId = payment.RazorpayOrderId,
                RazorpayPaymentId = payment.RazorpayPaymentId,
                CreatedAt = payment.CreatedAt,
                PaidAt = payment.PaidAt
            };
        }
    }
}

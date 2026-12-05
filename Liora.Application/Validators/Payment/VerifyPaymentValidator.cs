using FluentValidation;
using Liora.Application.DTOs.Payment;

namespace Liora.Application.Validators.Payment
{
    public class VerifyPaymentValidator : AbstractValidator<VerifyPaymentDto>
    {
        public VerifyPaymentValidator()
        {
            RuleFor(x => x.RazorpayOrderId)
                .NotEmpty()
                .WithMessage("Razorpay Order ID is required.");

            RuleFor(x => x.RazorpayPaymentId)
                .NotEmpty()
                .WithMessage("Razorpay Payment ID is required.");

            RuleFor(x => x.RazorpaySignature)
                .NotEmpty()
                .WithMessage("Razorpay Signature is required.");
        }
    }
} 

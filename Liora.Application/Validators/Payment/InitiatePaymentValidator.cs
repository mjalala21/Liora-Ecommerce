using FluentValidation;
using Liora.Application.DTOs.Payment;

namespace Liora.Application.Validators.Payment
{
    public class InitiatePaymentValidator : AbstractValidator<InitiatePaymentDto>
    {
        public InitiatePaymentValidator()
        {
            RuleFor(x => x.OrderId)
                .GreaterThan(0)
                .WithMessage("Order ID must be greater than zero.");
        }
    }
}

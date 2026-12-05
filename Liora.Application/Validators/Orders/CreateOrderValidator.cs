using FluentValidation;
using Liora.Application.DTOs.Orders;

namespace Liora.Application.Validators.Orders
{
    public class CreateOrderValidator : AbstractValidator<CreateOrderDto>
    {
        public CreateOrderValidator()
        {
            RuleFor(x => x.AddressId)
                .GreaterThan(0)
                .WithMessage("Please select a valid delivery address.");
        }
    }
}

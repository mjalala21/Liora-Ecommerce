using FluentValidation;
using Liora.Application.DTOs.Cart;

namespace Liora.Application.Validators.Cart
{
    public class UpdateCartItemValidator : AbstractValidator<UpdateCartItemDto>
    {
        public UpdateCartItemValidator()
        {
            RuleFor(x => x.Quantity)
                .GreaterThan(0)
                .WithMessage("Quantity must be at least 1.");
        }
    }
}
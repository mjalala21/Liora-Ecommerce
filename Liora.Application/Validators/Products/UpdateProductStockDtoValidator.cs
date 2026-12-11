using FluentValidation;
using Liora.Application.DTOs.Products;

namespace Liora.Application.Validators.Products
{
    public class UpdateProductStockDtoValidator
        : AbstractValidator<UpdateProductStockDto>
    {
        public UpdateProductStockDtoValidator()
        {
            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0)
                .WithMessage("Stock cannot be negative.");
        }
    }
}
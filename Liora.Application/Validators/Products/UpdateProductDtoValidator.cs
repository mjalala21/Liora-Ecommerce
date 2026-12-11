using FluentValidation;
using Liora.Application.DTOs.Products;

namespace Liora.Application.Validators.Products
{
    public class UpdateProductDtoValidator
        : AbstractValidator<UpdateProductDto>
    {
        public UpdateProductDtoValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty()
                .MaximumLength(150);

            RuleFor(p => p.Category)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(p => p.Price)
                .GreaterThan(0);
            RuleFor(p => p.OriginalPrice)
                .GreaterThan(0)
                .GreaterThanOrEqualTo(p => p.Price)
                .WithMessage("Original price must be greater than or equal to selling price.");

            RuleFor(p => p.Image)
                .MaximumLength(500);

            RuleFor(p => p.Material)
                .MaximumLength(100);

            RuleFor(p => p.Description)
                .MaximumLength(1000);

            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Text;

using FluentValidation;
using Liora.Application.DTOs.Products;

namespace Liora.Application.Validators.Products
{
    public class CreateProductDtoValidator : AbstractValidator<CreateProductDto>
    {
        public CreateProductDtoValidator()
        {
            RuleFor(p => p.Name)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(p => p.Category)
                .NotEmpty();

            RuleFor(p => p.Price)
                .GreaterThan(0);

            RuleFor(p => p.OriginalPrice)
                .GreaterThan(0);

            RuleFor(p => p.Stock)
                .GreaterThanOrEqualTo(0);
        }
    }
}

using FluentValidation;
using Liora.Application.DTOs.Address;

namespace Liora.Application.Validators.Address
{
    public class CreateAddressValidator : AbstractValidator<CreateAddressDto>
    {
        public CreateAddressValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.PhoneNumber)
                .NotEmpty()
                .Matches(@"^\+?[0-9]{10,15}$")
                .WithMessage("Please enter a valid phone number.");

            RuleFor(x => x.AddressLine)
                .NotEmpty()
                .MaximumLength(250);

            RuleFor(x => x.City)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.State)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.PostalCode)
                .NotEmpty()
                .MaximumLength(10);

            RuleFor(x => x.Country)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}

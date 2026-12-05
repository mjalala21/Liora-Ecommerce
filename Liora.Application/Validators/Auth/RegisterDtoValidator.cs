using FluentValidation;
using Liora.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.Validators.Auth
{
    public class RegisterDtoValidator : AbstractValidator<RegisterDto>
    {
        public RegisterDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("Full name is required.")
                                     .MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().WithMessage("Eamil is requered")
                                  .EmailAddress().WithMessage("Enter a valid email address.");
            RuleFor(x=>x.Password).NotEmpty().WithMessage("Password is required.")
                                  .MinimumLength(8).WithMessage("Password must contain at least 8 characters.");
            RuleFor(x => x.ConfirmPassword).NotEmpty().WithMessage("Please confirm your password.")
                                           .Equal(x => x.Password).WithMessage("Passwords do not match.");
        }
    }
}

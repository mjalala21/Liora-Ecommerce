using FluentValidation;
using Liora.Application.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Text;

namespace Liora.Application.Validators.Auth
{
    public class LoginDtoValidator : AbstractValidator<LoginDto>
    {
        public LoginDtoValidator() {
            RuleFor(x => x.Email)
                .NotEmpty()
                .WithMessage("Email is Required")
                .EmailAddress()
                .WithMessage("enter valid email");
            RuleFor(x => x.Password)
                .NotEmpty()
                .WithMessage("Password is required");

                }
    }
}

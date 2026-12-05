using FluentValidation;
using Liora.Application.DTOs.Admin;
using Liora.Domain.Enums; 

namespace Liora.Application.Validators.Admin
{
    public class UpdateAdminStatusDtoValidator : AbstractValidator<UpdateAdminStatusDto>
    {
        public UpdateAdminStatusDtoValidator()
        {
            RuleFor(x => x.Status)
                .NotEmpty()
                .WithMessage("Status is required.")
                .Must(status => Enum.TryParse<UserStatus>(status, true, out _))
                .WithMessage("Invalid status. Please provide a valid user status.");
        }
    }
} 
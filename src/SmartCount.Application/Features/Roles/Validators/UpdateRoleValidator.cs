
using FluentValidation;
using SmartCount.Application.Features.Roles.DTOs;

namespace SmartCount.Application.Features.Roles.Validators
{
    public class UpdateRoleValidator: AbstractValidator<UpdateRoleDto>
    {
        public UpdateRoleValidator() { 
        
            RuleFor(x => x.Name).NotEmpty().MaximumLength(256);

            RuleFor(x => x.Description).MaximumLength(256);
        }
    }
}

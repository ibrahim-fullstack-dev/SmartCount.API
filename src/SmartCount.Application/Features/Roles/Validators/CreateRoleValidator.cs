using FluentValidation;
using SmartCount.Application.Features.Roles.DTOs;

namespace SmartCount.Application.Features.Roles.Validators;

public class CreateRoleValidator : AbstractValidator<CreateRoleDto>
{
    public CreateRoleValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(256);

        RuleFor(x => x.Description).MaximumLength(500);
    }
}
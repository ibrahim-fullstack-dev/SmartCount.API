using FluentValidation;
using SmartCount.Application.Features.Users.DTOs;

namespace SmartCount.Application.Features.Users.Validators;

public class AssignRolesValidator : AbstractValidator<AssignRolesDto>
{
    public AssignRolesValidator()
    {
        RuleFor(x => x.RoleIds).NotEmpty();

        RuleForEach(x => x.RoleIds).GreaterThan(0);

        RuleFor(x => x.RoleIds).Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Duplicate role IDs are not allowed.");
    }
}
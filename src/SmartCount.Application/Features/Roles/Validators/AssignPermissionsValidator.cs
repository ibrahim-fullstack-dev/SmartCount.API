using FluentValidation;
using SmartCount.Application.Features.Roles.DTOs;

namespace SmartCount.Application.Features.Roles.Validators;

public class AssignPermissionsValidator : AbstractValidator<AssignPermissionsDto>
{
    public AssignPermissionsValidator()
    {
        RuleFor(x => x.PermissionIds).NotEmpty().WithMessage("At least one permission must be provided.");

        RuleForEach(x => x.PermissionIds).GreaterThan(0).WithMessage("Permission IDs must be greater than zero.");

        RuleFor(x => x.PermissionIds).Must(ids => ids.Distinct().Count() == ids.Count).WithMessage("Duplicate permission IDs are not allowed.");
    }
}
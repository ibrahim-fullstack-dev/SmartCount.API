using Microsoft.AspNetCore.Authorization;
using SmartCount.Application.Common.Interfaces;

namespace SmartCount.Api.Authorization;

public class PermissionAuthorizationHandler: AuthorizationHandler<PermissionRequirement>
{
    private readonly IPermissionService _permissionService;

    public PermissionAuthorizationHandler(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context,PermissionRequirement requirement)
    {
        if (context.User.Identity?.IsAuthenticated != true)
            return;

        var permissions = await _permissionService.GetCurrentUserPermissionsAsync();

        if (permissions.Contains(requirement.PermissionCode,StringComparer.Ordinal))
        {
            context.Succeed(requirement);
        }
    }
}
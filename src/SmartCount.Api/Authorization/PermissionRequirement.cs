using Microsoft.AspNetCore.Authorization;

namespace SmartCount.Api.Authorization;

public sealed class PermissionRequirement : IAuthorizationRequirement
{
    public string PermissionCode { get; }

    public PermissionRequirement(string permissionCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permissionCode);

        PermissionCode = permissionCode;
    }
}
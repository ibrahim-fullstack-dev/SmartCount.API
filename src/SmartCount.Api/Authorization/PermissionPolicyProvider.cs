using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SmartCount.Api.Authorization;

public sealed class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options): base(options)
    {
    }

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(AuthorizationConstants.PermissionPolicyPrefix, StringComparison.OrdinalIgnoreCase))
        {
            return base.GetPolicyAsync(policyName);
        }

        var permissionCode = policyName[AuthorizationConstants.PermissionPolicyPrefix.Length..];

        var policy = new AuthorizationPolicyBuilder().AddRequirements(new PermissionRequirement(permissionCode)).Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
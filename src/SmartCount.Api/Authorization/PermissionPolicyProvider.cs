using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;

namespace SmartCount.Api.Authorization;

public class PermissionPolicyProvider : DefaultAuthorizationPolicyProvider
{
    public const string PolicyPrefix = "Permission:";

    public PermissionPolicyProvider(IOptions<AuthorizationOptions> options): base(options)
    {
    }

    public override Task<AuthorizationPolicy?> GetPolicyAsync(string policyName)
    {
        if (!policyName.StartsWith(PolicyPrefix,StringComparison.OrdinalIgnoreCase))
        {
            return base.GetPolicyAsync(policyName);
        }

        var permissionCode = policyName[PolicyPrefix.Length..];

        var policy = new AuthorizationPolicyBuilder().AddRequirements(new PermissionRequirement(permissionCode)).Build();

        return Task.FromResult<AuthorizationPolicy?>(policy);
    }
}
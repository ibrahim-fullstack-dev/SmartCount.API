using Microsoft.AspNetCore.Authorization;

namespace SmartCount.Api.Authorization;

public class HasPermissionAttribute : AuthorizeAttribute
{
    public HasPermissionAttribute(string permissionCode)
    {
        Policy = $"{PermissionPolicyProvider.PolicyPrefix}{permissionCode}";
    }
}
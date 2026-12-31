using Microsoft.AspNetCore.Authorization;

namespace SmartCount.Api.Authorization;

public class HasPermissionAttribute : AuthorizeAttribute
{
    // Policy
    // Roles
    // AuthenticationSchemes 
    public HasPermissionAttribute(string permissionCode)
    {
        Policy = $"{AuthorizationConstants.PermissionPolicyPrefix}{permissionCode}";
    }
}
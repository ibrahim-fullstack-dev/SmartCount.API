
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartCount.Domain.Constants;
using SmartCount.Domain.Entities.Authorization;
using SmartCount.Infrastructure.Identity;

namespace SmartCount.Infrastructure.Persistence.Seeders;

public static class RolePermissionSeeder
{
    public static async Task SeedAsync(SmartCountContext context,RoleManager<ApplicationRole> roleManager,CancellationToken cancellationToken = default)
    {
        // 1. Find PlatformAdmin role
        var role = await roleManager.FindByNameAsync(RoleCodes.PlatformAdmin);

        if (role is null)
        {
            throw new InvalidOperationException("PlatformAdmin role was not found.");
        }

        // 2. Get all Platform permission codes
        var platformPermissionCodes = new[]
        {
            // Tenants
            PermissionCodes.Platform.Tenants.View,
            PermissionCodes.Platform.Tenants.Create,
            PermissionCodes.Platform.Tenants.Update,
            PermissionCodes.Platform.Tenants.Suspend,
            PermissionCodes.Platform.Tenants.Activate,
            PermissionCodes.Platform.Tenants.Delete,

            // Subscriptions
            PermissionCodes.Platform.Subscriptions.View,
            PermissionCodes.Platform.Subscriptions.Create,
            PermissionCodes.Platform.Subscriptions.Update,
            PermissionCodes.Platform.Subscriptions.Activate,
            PermissionCodes.Platform.Subscriptions.Renew,
            PermissionCodes.Platform.Subscriptions.Cancel,
            PermissionCodes.Platform.Subscriptions.Suspend,

            // Plans
            PermissionCodes.Platform.Plans.View,
            PermissionCodes.Platform.Plans.Create,
            PermissionCodes.Platform.Plans.Update,
            PermissionCodes.Platform.Plans.Activate,
            PermissionCodes.Platform.Plans.Deactivate,
            PermissionCodes.Platform.Plans.Delete,

            // Features
            PermissionCodes.Platform.Features.View,
            PermissionCodes.Platform.Features.Create,
            PermissionCodes.Platform.Features.Update,
            PermissionCodes.Platform.Features.Activate,
            PermissionCodes.Platform.Features.Deactivate,
            PermissionCodes.Platform.Features.Delete,

            // Currencies
            PermissionCodes.Platform.Currencies.View,
            PermissionCodes.Platform.Currencies.Create,
            PermissionCodes.Platform.Currencies.Update,
            PermissionCodes.Platform.Currencies.Activate,
            PermissionCodes.Platform.Currencies.Deactivate,
            PermissionCodes.Platform.Currencies.Delete
        };

        // 3. Load permissions from database
        var permissions = await context.Permissions.Where(x => platformPermissionCodes.Contains(x.Code)).ToListAsync(cancellationToken);

        if (permissions.Count != platformPermissionCodes.Length)
        {
            throw new InvalidOperationException("Some Platform permissions are missing. Run PermissionSeeder first.");
        }

        // 4. Get existing role permissions
        var existingPermissionIds = await context.RolePermissions.Where(x => x.RoleId == role.Id).Select(x => x.PermissionId).ToListAsync(cancellationToken);

        // 5. Add missing role permissions
        var newRolePermissions = permissions.Where(x => !existingPermissionIds.Contains(x.Id)).Select(x => RolePermission.Create(role.Id, x.Id)).ToList();

        if (newRolePermissions.Count == 0)
            return;

        await context.RolePermissions.AddRangeAsync(newRolePermissions,cancellationToken);

        await context.SaveChangesAsync(cancellationToken);
    }
}

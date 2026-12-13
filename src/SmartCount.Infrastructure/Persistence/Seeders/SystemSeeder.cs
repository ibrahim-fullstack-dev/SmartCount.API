
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartCount.Domain.Constants;
using SmartCount.Domain.Entities.Authorization;
using SmartCount.Infrastructure.Identity;

namespace SmartCount.Infrastructure.Persistence.Seeders;

public class SystemSeeder
{
    private readonly SmartCountContext _context;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;

    public SystemSeeder(SmartCountContext context,RoleManager<ApplicationRole> roleManager,UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _roleManager = roleManager;
        _userManager = userManager;
    }

    public async Task SeedAsync(string adminEmail,string adminPassword,CancellationToken cancellationToken = default)
    {
        // 1. Seed Permissions.
        await SeedPermissionsAsync(cancellationToken);

        // 2. Seed Platform Admin Role.
        var platformAdminRole = await SeedRolesAsync();

        // 3. Seed Role Permissions.
        await SeedRolePermissionsAsync(
            platformAdminRole,
            cancellationToken);

        // 4. Create Initial Platform Admin.
        await CreatePlatformAdminAsync(adminEmail, adminPassword);
    }

    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        var existingCodes = await _context.Permissions
            .Select(x => x.Code)
            .ToHashSetAsync(cancellationToken);

        var newPermissions = Permissions.All
            .Where(code => !existingCodes.Contains(code))
            .Select(code => Permission.Create(code, code))
            .ToList();

        if (newPermissions.Count == 0)
            return;

        await _context.Permissions.AddRangeAsync(
            newPermissions,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<ApplicationRole> SeedRolesAsync()
    {
        var role = await _roleManager.FindByNameAsync(
            RoleCodes.PlatformAdmin);

        if (role is not null)
            return role;

        role = new ApplicationRole
        {
            Name = RoleCodes.PlatformAdmin,
            TenantId = null,
            IsSystem = true,
            IsActive = true
        };

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join(
                ", ",
                result.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Failed to create Platform Admin role: {errors}");
        }

        return role;
    }

    private async Task SeedRolePermissionsAsync(ApplicationRole role,CancellationToken cancellationToken)
    {
        var permissionCodes = Permissions.All.ToArray();

        var permissions = await _context.Permissions
            .Where(x => permissionCodes.Contains(x.Code))
            .ToListAsync(cancellationToken);

        if (permissions.Count != permissionCodes.Length)
        {
            throw new InvalidOperationException(
                "Some required permissions are missing from the database.");
        }

        var existingPermissionIds = await _context.RolePermissions
            .Where(x => x.RoleId == role.Id)
            .Select(x => x.PermissionId)
            .ToHashSetAsync(cancellationToken);

        var newRolePermissions = permissions
            .Where(x => !existingPermissionIds.Contains(x.Id))
            .Select(x => RolePermission.Create(role.Id, x.Id))
            .ToList();

        if (newRolePermissions.Count == 0)
            return;

        await _context.RolePermissions.AddRangeAsync(
            newRolePermissions,
            cancellationToken);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task CreatePlatformAdminAsync(string email,string password)
    {
        // Check whether a Platform Admin already exists.
        var admins = await _userManager.GetUsersInRoleAsync(
            RoleCodes.PlatformAdmin);

        if (admins.Count > 0)
        {
            Console.WriteLine(
                "Platform Admin already exists. No changes were made.");

            return;
        }

        // Ensure the email is not already used.
        var existingUser = await _userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            throw new InvalidOperationException(
                "The specified email already belongs to another user.");
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            TenantId = null,
            IsSystem = true,
            IsActive = true,
            EmailConfirmed = true
        };

        var createResult = await _userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                createResult.Errors.Select(x => x.Description));

            throw new InvalidOperationException(
                $"Failed to create Platform Admin: {errors}");
        }

        var roleResult = await _userManager.AddToRoleAsync(
            user,
            RoleCodes.PlatformAdmin);

        if (!roleResult.Succeeded)
        {
            var errors = string.Join(
                ", ",
                roleResult.Errors.Select(x => x.Description));

            var deleteResult = await _userManager.DeleteAsync(user);

            if (!deleteResult.Succeeded)
            {
                errors += Environment.NewLine +
                    "Failed to delete the created user: " +
                    string.Join(
                        ", ",
                        deleteResult.Errors.Select(x => x.Description));
            }

            throw new InvalidOperationException(
                $"Failed to assign Platform Admin role: {errors}");
        }

        Console.WriteLine(
            "Initial Platform Admin created successfully.");
    }
}

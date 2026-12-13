
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Exceptions;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Application.Features.Roles.DTOs;
using SmartCount.Application.Features.Roles.Interfaces;
using SmartCount.Domain.Entities.Authorization;
using SmartCount.Infrastructure.Identity;
using SmartCount.Infrastructure.Persistence;

namespace SmartCount.Infrastructure.Identity;

public class RoleService : IRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly SmartCountContext _context;
    private readonly ICurrentUser _currentUser;

    public RoleService(RoleManager<ApplicationRole> roleManager,SmartCountContext context,ICurrentUser currentUser)
    {
        _roleManager = roleManager;
        _context = context;
        _currentUser = currentUser;
    }


    public async Task<RoleDto> CreateRoleAsync(CreateRoleDto request,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        var role = new ApplicationRole
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            TenantId = _currentUser.TenantId.Value,
            IsSystem = false,
            IsActive = true,
            IsDeleted = false
        };

        var result = await _roleManager.CreateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(x => x.Description));

            throw new ConflictException(errors);
        }

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            IsSystem = role.IsSystem,
            IsActive = role.IsActive,
            Permissions = Array.Empty<string>()
        };
    }

    public async Task<RoleDto> UpdateRoleAsync(int roleId,UpdateRoleDto request,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        var role = await _context.Roles.FirstOrDefaultAsync(x => x.Id == roleId && x.TenantId == _currentUser.TenantId.Value&& !x.IsDeleted,cancellationToken);

        if (role is null)
            throw new NotFoundException("Role not found.");

        if (role.IsSystem)
            throw new ForbiddenException("System roles cannot be modified.");

        role.Name = request.Name.Trim();
        role.Description = request.Description?.Trim();

        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(x => x.Description));
            throw new ConflictException(errors);
        }

        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            IsSystem = role.IsSystem,
            IsActive = role.IsActive,
            Permissions = await _context.RolePermissions.Where(x => x.RoleId == role.Id).Join(_context.Permissions, rp => rp.PermissionId, p => p.Id,(rp, p) => p.Code).ToListAsync(cancellationToken)
        };
    }

    public async Task<IReadOnlyCollection<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        var tenantId = _currentUser.TenantId.Value;

        // 1. Get tenant roles.
        var roles = await _context.Roles
            .AsNoTracking()
            .Where(x => x.TenantId == tenantId && !x.IsDeleted)
            .ToListAsync(cancellationToken);

        if (roles.Count == 0)
            return Array.Empty<RoleDto>();

        // 2. Get permissions for these roles.
        var roleIds = roles.Select(x => x.Id).ToList();

        var permissions = await _context.RolePermissions
            .AsNoTracking()
            .Where(rp => roleIds.Contains(rp.RoleId))
            .Join(
                _context.Permissions,
                rp => rp.PermissionId,
                permission => permission.Id,
                (rp, permission) => new
                {
                    rp.RoleId,
                    permission.Code
                })
            .ToListAsync(cancellationToken);

        // 3. Map roles to DTOs.
        var result = roles.Select(role => new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            IsSystem = role.IsSystem,
            IsActive = role.IsActive,

            Permissions = permissions
                .Where(x => x.RoleId == role.Id)
                .Select(x => x.Code)
                .ToList()
        }).ToList();

        return result;
    }

    public async Task<RoleDto?> GetRoleByIdAsync(int roleId,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        var tenantId = _currentUser.TenantId.Value;

        // 1. Get the requested tenant role.
        var role = await _context.Roles
            .AsNoTracking()
            .FirstOrDefaultAsync(
                x => x.Id == roleId
                     && x.TenantId == tenantId
                     && !x.IsDeleted,
                cancellationToken);

        if (role is null)
            throw new NotFoundException("Role not found.");

        // 2. Get the role permissions.
        var permissions = await _context.RolePermissions
            .AsNoTracking()
            .Where(rp => rp.RoleId == role.Id)
            .Join(
                _context.Permissions,
                rp => rp.PermissionId,
                permission => permission.Id,
                (rp, permission) => permission.Code)
            .ToListAsync(cancellationToken);

        // 3. Map role to DTO.
        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name!,
            Description = role.Description,
            IsSystem = role.IsSystem,
            IsActive = role.IsActive,
            Permissions = permissions
        };
    }

    public async Task DeleteRoleAsync(int roleId,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        var role = await _context.Roles
            .FirstOrDefaultAsync(x => x.Id == roleId &&x.TenantId == _currentUser.TenantId.Value &&!x.IsDeleted,cancellationToken);

        if (role is null)
            throw new NotFoundException("Role not found.");

        if (role.IsSystem)
            throw new ForbiddenException("System roles cannot be deleted.");

        role.IsDeleted = true;
        role.IsActive = false;

        var result = await _roleManager.UpdateAsync(role);

        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(x => x.Description));
            throw new ConflictException(errors);
        }
    }

    public async Task AssignPermissionsAsync(int roleId,AssignPermissionsDto request,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        // 1. Get the tenant role.
        var role = await _context.Roles
            .FirstOrDefaultAsync(x => x.Id == roleId &&x.TenantId == _currentUser.TenantId.Value &&!x.IsDeleted,cancellationToken);

        if (role is null)
            throw new NotFoundException("Role not found.");

        // 2. Protect system roles.
        if (role.IsSystem)
            throw new ForbiddenException("System roles cannot be modified.");

        var permissionIds = request.PermissionIds.ToList();

        // 3. Get all requested active permissions.
        var permissions = await _context.Permissions
            .Where(x => permissionIds.Contains(x.Id) && x.IsActive)
            .ToListAsync(cancellationToken);

        if (permissions.Count != permissionIds.Count)
            throw new NotFoundException("One or more permissions were not found or are inactive.");

        // 4. Prevent assigning platform permissions to tenant roles.
        if (permissions.Any(x => x.Code.StartsWith("PLATFORM.", StringComparison.Ordinal)))
            throw new ForbiddenException("Platform permissions cannot be assigned to tenant roles.");

        // 5. Find already assigned permissions.
        var existingPermissionIds = await _context.RolePermissions
            .Where(x => x.RoleId == roleId && permissionIds.Contains(x.PermissionId))
            .Select(x => x.PermissionId)
            .ToListAsync(cancellationToken);

        // 6. Add only missing permissions.
        var newRolePermissions = permissionIds
            .Except(existingPermissionIds)
            .Select(permissionId => RolePermission.Create(roleId, permissionId))
            .ToList();

        if (newRolePermissions.Count == 0)
            return;

        _context.RolePermissions.AddRange(newRolePermissions);

        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task RemovePermissionsAsync(int roleId,RemovePermissionsDto request,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Authenticated tenant is required.");

        // 1. Get the tenant role.
        var role = await _context.Roles
            .FirstOrDefaultAsync(x => x.Id == roleId &&x.TenantId == _currentUser.TenantId.Value &&!x.IsDeleted,cancellationToken);

        if (role is null)
            throw new NotFoundException("Role not found.");

        // 2. Protect system roles.
        if (role.IsSystem)
            throw new ForbiddenException("System roles cannot be modified.");

        var permissionIds = request.PermissionIds.ToList();

        // 3. Get existing role permissions.
        var rolePermissions = await _context.RolePermissions
            .Where(x =>
                x.RoleId == roleId &&
                permissionIds.Contains(x.PermissionId))
            .ToListAsync(cancellationToken);

        // 4. Remove the selected relationships.
        if (rolePermissions.Count == 0)
            return;

        _context.RolePermissions.RemoveRange(rolePermissions);

        await _context.SaveChangesAsync(cancellationToken);
    }


}

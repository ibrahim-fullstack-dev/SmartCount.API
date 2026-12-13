
using SmartCount.Application.Features.Roles.DTOs;

namespace SmartCount.Application.Features.Roles.Interfaces;

public interface IRoleService
{
    // Create Role
    Task<RoleDto> CreateRoleAsync(CreateRoleDto request,CancellationToken cancellationToken = default);

    // Update Role
    Task<RoleDto> UpdateRoleAsync(int roleId,UpdateRoleDto request,CancellationToken cancellationToken = default);

    // Get Roles
    Task<IReadOnlyCollection<RoleDto>> GetRolesAsync(CancellationToken cancellationToken = default);

    // Get Role By Id
    Task<RoleDto?> GetRoleByIdAsync(int roleId,CancellationToken cancellationToken = default);

    // Delete Role
    Task DeleteRoleAsync(int roleId, CancellationToken cancellationToken = default);

    // Assign Permissions
    Task AssignPermissionsAsync(int roleId,AssignPermissionsDto request,CancellationToken cancellationToken = default);

    // Remove Permissions
    Task RemovePermissionsAsync(int roleId,RemovePermissionsDto request,CancellationToken cancellationToken = default);
}

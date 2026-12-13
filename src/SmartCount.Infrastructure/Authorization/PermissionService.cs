using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Infrastructure.Persistence;

namespace SmartCount.Infrastructure.Authorization;

public class PermissionService : IPermissionService
{
    private readonly SmartCountContext _context;
    private readonly ICurrentUser _currentUser;

    public PermissionService(SmartCountContext context,ICurrentUser currentUser)
    {
        _context = context;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyCollection<string>> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default)
    {
        // 1. Ensure the user is authenticated.
        if (!_currentUser.IsAuthenticated || !_currentUser.UserId.HasValue)
            return Array.Empty<string>();

        var userId = _currentUser.UserId.Value;
        var tenantId = _currentUser.TenantId;

        // 2. Get permissions through the user's roles.
        var permissions = await (
            from user in _context.Users.AsNoTracking()

            join userRole in _context.UserRoles
                on user.Id equals userRole.UserId

            join role in _context.Roles
                on userRole.RoleId equals role.Id

            join rolePermission in _context.RolePermissions
                on role.Id equals rolePermission.RoleId

            join permission in _context.Permissions
                on rolePermission.PermissionId equals permission.Id

            where user.Id == userId
                  && user.IsActive
                  && user.TenantId == tenantId
                  && role.IsActive
                  && role.TenantId == tenantId
                  && permission.IsActive

            select permission.Code
        )
        .Distinct()
        .ToListAsync(cancellationToken);

        return permissions;
    }
}
using SmartCount.Domain.Common;

namespace SmartCount.Domain.Entities.Authorization;

public class RolePermission
{
    public int RoleId { get; private set; }

    public int PermissionId { get; private set; }

    private RolePermission() { }

    private RolePermission(int roleId, int permissionId)
    {
        Guard.AgainstInvalidId(roleId, nameof(RoleId));
        Guard.AgainstInvalidId(permissionId, nameof(PermissionId));

        RoleId = roleId;
        PermissionId = permissionId;
    }

    public static RolePermission Create(int roleId, int permissionId)
    {
        return new RolePermission(roleId, permissionId);
    }
}
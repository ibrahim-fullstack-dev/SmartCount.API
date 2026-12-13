namespace SmartCount.Application.Features.Roles.DTOs;

public class RemovePermissionsDto
{
    public IReadOnlyCollection<int> PermissionIds { get; set; } = Array.Empty<int>();
}
namespace SmartCount.Application.Features.Roles.DTOs;

public class AssignPermissionsDto
{
    public IReadOnlyCollection<int> PermissionIds { get; set; } = Array.Empty<int>();
}
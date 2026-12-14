namespace SmartCount.Application.Features.Users.DTOs;

public class AssignRolesDto
{
    public IReadOnlyCollection<int> RoleIds { get; set; } = [];
}
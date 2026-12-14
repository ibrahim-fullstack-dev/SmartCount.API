namespace SmartCount.Application.Features.Users.DTOs;

public class RemoveRolesDto
{
    public IReadOnlyCollection<int> RoleIds { get; set; } = [];
}
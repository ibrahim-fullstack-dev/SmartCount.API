namespace SmartCount.Application.Features.Roles.DTOs;

public class RoleDto
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public bool IsSystem { get; set; }

    public bool IsActive { get; set; }

    public IReadOnlyCollection<string> Permissions { get; set; } = Array.Empty<string>();
}
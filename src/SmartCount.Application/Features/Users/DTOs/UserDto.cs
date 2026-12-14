namespace SmartCount.Application.Features.Users.DTOs;

public class UserDto
{
    public int Id { get; set; }

    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }

    public IReadOnlyCollection<string> Roles { get; set; } = [];
}
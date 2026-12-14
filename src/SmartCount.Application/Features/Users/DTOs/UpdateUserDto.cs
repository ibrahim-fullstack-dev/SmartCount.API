namespace SmartCount.Application.Features.Users.DTOs;

public class UpdateUserDto
{
    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public bool IsActive { get; set; }
}
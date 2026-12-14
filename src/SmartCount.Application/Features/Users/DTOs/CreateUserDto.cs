namespace SmartCount.Application.Features.Users.DTOs;

public class CreateUserDto
{
    public string UserName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? PhoneNumber { get; set; }

    public string Password { get; set; } = null!;

    public bool IsActive { get; set; } = true;
}
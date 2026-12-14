using SmartCount.Application.Features.Users.DTOs;

namespace SmartCount.Application.Features.Users.Interfaces;

public interface IUserService
{
    Task<UserDto> CreateUserAsync(CreateUserDto request,CancellationToken cancellationToken = default);

    Task<UserDto> UpdateUserAsync(int userId,UpdateUserDto request,CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<UserDto>> GetUsersAsync(CancellationToken cancellationToken = default);

    Task<UserDto> GetUserByIdAsync(int userId,CancellationToken cancellationToken = default);

    Task ActivateUserAsync(int userId, CancellationToken cancellationToken = default);

    Task DeactivateUserAsync(int userId, CancellationToken cancellationToken = default);

    Task DeleteUserAsync(int userId,CancellationToken cancellationToken = default);

    Task AssignRolesAsync(int userId,AssignRolesDto request,CancellationToken cancellationToken = default);

    Task RemoveRolesAsync(int userId,RemoveRolesDto request,CancellationToken cancellationToken = default);
}
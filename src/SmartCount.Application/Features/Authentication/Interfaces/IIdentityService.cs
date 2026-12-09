using SmartCount.Application.Features.Authentication.Models;

namespace SmartCount.Application.Features.Authentication.Interfaces;

public interface IIdentityService
{
    Task<AuthenticatedUser> RegisterAsync(string name,string code,string domain,string email,string password,CancellationToken cancellationToken = default);

    Task<AuthenticatedUser?> LoginAsync(string email,string password,CancellationToken cancellationToken = default);

    Task<AuthenticatedUser?> GetUserByIdAsync(int userId, CancellationToken cancellationToken = default);
}

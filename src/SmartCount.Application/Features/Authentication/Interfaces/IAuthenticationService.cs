using SmartCount.Application.Features.Authentication.DTOs;

namespace SmartCount.Application.Features.Authentication.Interfaces;

public interface IAuthenticationService
{
    Task<AuthenticationResponse> RegisterAsync(RegisterRequest request,CancellationToken cancellationToken = default);

    Task<AuthenticationResponse> LoginAsync(LoginRequest request,CancellationToken cancellationToken = default);

    Task<AuthenticationResponse> RefreshAsync(RefreshTokenRequest request,CancellationToken cancellationToken = default);

    Task LogoutAsync(LogoutRequest request,CancellationToken cancellationToken = default);
}
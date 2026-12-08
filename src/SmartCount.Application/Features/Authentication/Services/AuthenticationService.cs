using SmartCount.Application.Features.Authentication.DTOs;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Application.Features.Authentication.Models;

namespace SmartCount.Application.Features.Authentication.Services;

public class AuthenticationService: IAuthenticationService
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;

    public AuthenticationService(IIdentityService identityService, ITokenService tokenService)
    {
        _identityService = identityService;
        _tokenService = tokenService;
    }

    public async Task<AuthenticationResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken = default)
    {
        AuthenticatedUser user = await _identityService.RegisterAsync(request.TenantName,request.TenantCode,request.TenantDomain,request.Email,request.Password,cancellationToken);

        return CreateAuthenticationResponse(user);

    }

    public async Task<AuthenticationResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
    {
        AuthenticatedUser? user = await _identityService.LoginAsync(request.Email, request.Password, cancellationToken);

        if(user is null)
            throw new UnauthorizedAccessException("Invalid email or password.");


       return CreateAuthenticationResponse(user);
    }

    private AuthenticationResponse CreateAuthenticationResponse(AuthenticatedUser user)
    {
        GeneratedToken accessToken = _tokenService.GenerateAccessToken(user);
        GeneratedToken refreshToken = _tokenService.GenerateRefreshToken();

        return new AuthenticationResponse
        {
            AccessToken = accessToken.Value,
            AccessTokenExpiration = accessToken.ExpiresAt,

            RefreshToken = refreshToken.Value,
            RefreshTokenExpiration = refreshToken.ExpiresAt,

            User = new UserInfoDto
            {
                Id = user.Id,
                Email = user.Email,
                TenantId = user.TenantId
            }
        };
    }
}
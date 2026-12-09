using SmartCount.Application.Common.Interfaces;
using SmartCount.Application.Features.Authentication.DTOs;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Application.Features.Authentication.Models;
using SmartCount.Domain.Entities.Authentication;

namespace SmartCount.Application.Features.Authentication.Services;

public class AuthenticationService : IAuthenticationService
{
    private readonly IIdentityService _identityService;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AuthenticationService(IIdentityService identityService,ITokenService tokenService,IRefreshTokenRepository refreshTokenRepository,IUnitOfWork unitOfWork)
    {
        _identityService = identityService;
        _tokenService = tokenService;
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthenticationResponse> RegisterAsync(RegisterRequest request,CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                AuthenticatedUser user = await _identityService.RegisterAsync(request.TenantName,request.TenantCode,request.TenantDomain,request.Email,request.Password,ct);

                return await CreateAuthenticationResponseAsync(user, ct);
            },
            cancellationToken);
    }

    public async Task<AuthenticationResponse> LoginAsync(LoginRequest request,CancellationToken cancellationToken = default)
    {
        AuthenticatedUser? user = await _identityService.LoginAsync(request.Email,request.Password,cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return await _unitOfWork.ExecuteInTransactionAsync(ct => CreateAuthenticationResponseAsync(user, ct), cancellationToken);
    }

    public async Task<AuthenticationResponse> RefreshAsync(RefreshTokenRequest request,CancellationToken cancellationToken = default)
    {
        return await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    throw new UnauthorizedAccessException("Invalid refresh token.");
                }

                // 1. Hash the received refresh token
                string tokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

                // 2. Find the existing refresh token
                RefreshToken? existingToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash,ct);

                DateTime now = DateTime.UtcNow;

                if (existingToken is null || !existingToken.IsActive(now))
                {
                    throw new UnauthorizedAccessException("Invalid or expired refresh token.");
                }

                // 3. Get the associated user
                AuthenticatedUser? user = await _identityService.GetUserByIdAsync(existingToken.UserId,ct);

                if (user is null)
                {
                    throw new UnauthorizedAccessException("Invalid refresh token.");
                }

                // 4. Generate new tokens
                GeneratedToken accessToken = _tokenService.GenerateAccessToken(user);

                GeneratedToken refreshToken = _tokenService.GenerateRefreshToken();

                string newTokenHash = _tokenService.HashRefreshToken(refreshToken.Value);

                // 5. Create the new refresh token
                RefreshToken newToken = RefreshToken.Create(user.Id,newTokenHash,refreshToken.ExpiresAt,now);

                await _refreshTokenRepository.AddAsync(newToken, ct);

                // Save to obtain the new token ID
                await _unitOfWork.SaveChangesAsync(ct);

                // 6. Revoke the old token and link it to the new token
                existingToken.Revoke(now, newToken.Id);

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
            },
            cancellationToken);
    }

    private async Task<AuthenticationResponse> CreateAuthenticationResponseAsync(AuthenticatedUser user,CancellationToken cancellationToken)
    {
        GeneratedToken accessToken = _tokenService.GenerateAccessToken(user);

        GeneratedToken refreshToken = _tokenService.GenerateRefreshToken();

        string tokenHash = _tokenService.HashRefreshToken(refreshToken.Value);

        RefreshToken refreshTokenEntity = RefreshToken.Create(user.Id,tokenHash,refreshToken.ExpiresAt,DateTime.UtcNow);

        await _refreshTokenRepository.AddAsync(refreshTokenEntity, cancellationToken);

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

    public async Task LogoutAsync(LogoutRequest request,CancellationToken cancellationToken = default)
    {
        await _unitOfWork.ExecuteInTransactionAsync(async ct =>
            {
                if (string.IsNullOrWhiteSpace(request.RefreshToken))
                {
                    throw new UnauthorizedAccessException( "Invalid refresh token.");
                }

                // 1. Hash the received token
                string tokenHash = _tokenService.HashRefreshToken(request.RefreshToken);

                // 2. Find the refresh token
                RefreshToken? refreshToken = await _refreshTokenRepository.GetByTokenHashAsync(tokenHash,ct);

                if (refreshToken is null)
                {
                    throw new UnauthorizedAccessException("Invalid refresh token.");
                }

                // 3. Revoke the token if it is still active
                if (refreshToken.IsActive(DateTime.UtcNow))
                {
                    refreshToken.Revoke(DateTime.UtcNow);
                }

                return true;
            },
            cancellationToken);
    }
}
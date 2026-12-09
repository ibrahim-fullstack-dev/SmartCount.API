using SmartCount.Application.Features.Authentication.Models;

namespace SmartCount.Application.Features.Authentication.Interfaces;

public interface ITokenService
{
    GeneratedToken GenerateAccessToken(AuthenticatedUser user);

    GeneratedToken GenerateRefreshToken();

    string HashRefreshToken(string refreshToken);
}

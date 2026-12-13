using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Application.Features.Authentication.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SmartCount.Infrastructure.Security;

public class TokenService : ITokenService
{
    private readonly JwtSettings _jwtSettings;

    public TokenService(IOptions<JwtSettings> jwtOptions)
    {
        _jwtSettings = jwtOptions.Value;
    }

    public GeneratedToken GenerateAccessToken(AuthenticatedUser user)
    {
        var now = DateTime.UtcNow;

        // 1. Create Claims
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        if (user.TenantId.HasValue)
        {
            claims.Add(new Claim("tenant_id", user.TenantId.Value.ToString()));
        }

        // 2. Create Signing Key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

        var credentials = new SigningCredentials(key,SecurityAlgorithms.HmacSha256);

        // 3. Set Expiration
        var expiration = now.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes);

        // 4. Create JWT
        var token = new JwtSecurityToken(
            issuer: _jwtSettings.Issuer,
            audience: _jwtSettings.Audience,
            claims: claims,
            notBefore: now,
            expires: expiration,
            signingCredentials: credentials);

        // 5. Generate Token String
        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

        return new GeneratedToken(tokenValue, expiration);
    }

    public GeneratedToken GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        var tokenValue = Convert.ToBase64String(randomBytes);

        var expiration = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays);

        return new GeneratedToken(tokenValue, expiration);
    }

    public string HashRefreshToken(string refreshToken)
    {
        var tokenBytes = Encoding.UTF8.GetBytes(refreshToken);

        var hashBytes = SHA256.HashData(tokenBytes);

        return Convert.ToHexString(hashBytes);
    }
}
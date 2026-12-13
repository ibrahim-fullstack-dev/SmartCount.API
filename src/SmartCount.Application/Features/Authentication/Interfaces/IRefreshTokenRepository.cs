using SmartCount.Domain.Entities.Authentication;

namespace SmartCount.Application.Features.Authentication.Interfaces;

public interface IRefreshTokenRepository
{
    Task AddAsync(RefreshToken refreshToken,CancellationToken cancellationToken = default);

    Task<RefreshToken?> GetByTokenHashAsync(string tokenHash,CancellationToken cancellationToken = default);

}
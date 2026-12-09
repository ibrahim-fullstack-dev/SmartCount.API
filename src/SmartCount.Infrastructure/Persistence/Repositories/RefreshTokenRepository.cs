using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Domain.Entities.Authentication;

namespace SmartCount.Infrastructure.Persistence.Repositories;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly SmartCountContext _context;

    public RefreshTokenRepository(SmartCountContext context)
    {
        _context = context;
    }

    public async Task AddAsync(RefreshToken refreshToken,CancellationToken cancellationToken = default)
    {
        await _context.RefreshTokens.AddAsync(refreshToken,cancellationToken);
    }

    public async Task<RefreshToken?> GetByTokenHashAsync(string tokenHash,CancellationToken cancellationToken = default)
    {
        return await _context.RefreshTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash,cancellationToken);
    }
}
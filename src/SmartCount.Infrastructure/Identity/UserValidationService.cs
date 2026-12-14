using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Infrastructure.Persistence;

namespace SmartCount.Infrastructure.Identity;

public class UserValidationService : IUserValidationService
{
    private readonly SmartCountContext _context;

    public UserValidationService(SmartCountContext context)
    {
        _context = context;
    }

    public async Task<bool> IsUserActiveAsync(int userId,CancellationToken cancellationToken = default)
    {
        return await _context.Users.AnyAsync(user => user.Id == userId && user.IsActive && !user.IsDeleted,cancellationToken);
    }
}
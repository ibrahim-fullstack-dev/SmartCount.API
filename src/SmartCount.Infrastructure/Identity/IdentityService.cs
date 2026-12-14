using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Application.Features.Authentication.Models;
using SmartCount.Domain.Entities.Tenancy;
using SmartCount.Infrastructure.Persistence;
using System.Data.Common;

namespace SmartCount.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SmartCountContext _context;

    public IdentityService(UserManager<ApplicationUser> userManager,SmartCountContext context)
    {
        _userManager = userManager;
        _context = context;
    }

    public async Task<AuthenticatedUser> RegisterAsync(string name,string code,string domain,string email,string password,CancellationToken cancellationToken = default)
    {
        // 1. Create Tenant
        Tenant tenant = Tenant.Create(code, name, domain);

        _context.Tenants.Add(tenant);

        await _context.SaveChangesAsync(cancellationToken);

        // 2. Create User
        ApplicationUser user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            TenantId = tenant.Id,
            IsActive = true,
            IsSystem = false
        };

        IdentityResult result = await _userManager.CreateAsync(user, password);

        if (!result.Succeeded)
        {
            string errors = string.Join(
                ", ",
                result.Errors.Select(error => error.Description));

            throw new InvalidOperationException(errors);
        }

        return new AuthenticatedUser(
            user.Id,
            user.Email!,
            user.TenantId);
    }

    public async Task<AuthenticatedUser?> LoginAsync(string email,string password,CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await _userManager.FindByEmailAsync(email);

        if (user is null || !user.IsActive || user.IsDeleted)
            return null;

        bool isPasswordValid = await _userManager.CheckPasswordAsync(user, password);

        if (!isPasswordValid)
            return null;

        // Check Tenant status
        if (user.TenantId.HasValue)
        {
            Tenant? tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.Id == user.TenantId.Value, cancellationToken);

            if (tenant is null || !tenant.IsActive || tenant.IsSuspended)
                return null;
        }

        return new AuthenticatedUser(user.Id,user.Email!,user.TenantId);
    }

    public async Task<AuthenticatedUser?> GetUserByIdAsync(int userId,CancellationToken cancellationToken = default)
    {
        ApplicationUser? user = await _userManager.Users.FirstOrDefaultAsync(user => user.Id == userId,cancellationToken);

        if (user is null || !user.IsActive)
            return null;

        if (user.TenantId.HasValue)
        {
            Tenant? tenant = await _context.Tenants.FirstOrDefaultAsync(tenant => tenant.Id == user.TenantId.Value,cancellationToken);

            if (tenant is null || !tenant.IsActive || tenant.IsSuspended)
            {
                return null;
            }
        }

        return new AuthenticatedUser(user.Id,user.Email!,user.TenantId);
    }
}
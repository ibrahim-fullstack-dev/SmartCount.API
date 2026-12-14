
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SmartCount.Application.Common.Exceptions;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Application.Features.Users.DTOs;
using SmartCount.Application.Features.Users.Interfaces;
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Exceptions;
using SmartCount.Infrastructure.Persistence;

namespace SmartCount.Infrastructure.Identity;

public class UserService : IUserService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICurrentUser _currentUser;
    private readonly SmartCountContext _context;

    public UserService(
        UserManager<ApplicationUser> userManager,
        ICurrentUser currentUser,
        SmartCountContext context)
    {
        _userManager = userManager;
        _currentUser = currentUser;
        _context = context;
    }

    public async Task<UserDto> CreateUserAsync(
        CreateUserDto request,
        CancellationToken cancellationToken = default)
    {
       var tenantId = GetRequiredTenantId();

        var user = new ApplicationUser
        {
            UserName = request.UserName.Trim(),
            Email = request.Email.Trim(),
            PhoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
                ? null
                : request.PhoneNumber.Trim(),

            TenantId = tenantId,
            IsActive = true,
            IsSystem = false,
            IsDeleted = false
        };

        var result = await _userManager.CreateAsync(user, request.Password);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = []
        };
    }

    public async Task<UserDto> UpdateUserAsync(
        int userId,
        UpdateUserDto request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();

        Guard.AgainstInvalidId(userId, nameof(userId));

        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Id == userId
                     && x.TenantId == tenantId
                     && !x.IsSystem
                     && !x.IsDeleted,
                cancellationToken);

        if (user is null)
            throw new NotFoundException("User not found.");

        var userName = request.UserName.Trim();
        var email = request.Email.Trim();

        var phoneNumber = string.IsNullOrWhiteSpace(request.PhoneNumber)
            ? null
            : request.PhoneNumber.Trim();

        // Determine which values have actually changed.
        var userNameChanged = !string.Equals(
            user.UserName,
            userName,
            StringComparison.Ordinal);

        var emailChanged = !string.Equals(
            user.Email,
            email,
            StringComparison.OrdinalIgnoreCase);

        var phoneNumberChanged = !string.Equals(
            user.PhoneNumber,
            phoneNumber,
            StringComparison.Ordinal);

        await using var transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        if (userNameChanged)
        {
            var result = await _userManager.SetUserNameAsync(user, userName);

            if (!result.Succeeded)
                ThrowIdentityErrors(result);
        }

        if (emailChanged)
        {
            var result = await _userManager.SetEmailAsync(user, email);

            if (!result.Succeeded)
                ThrowIdentityErrors(result);

            user.EmailConfirmed = false;
        }

        if (phoneNumberChanged)
        {
            var result = await _userManager.SetPhoneNumberAsync(
                user,
                phoneNumber);

            if (!result.Succeeded)
                ThrowIdentityErrors(result);

            user.PhoneNumberConfirmed = false;
        }

        // Persist the confirmation flags.
        if (emailChanged || phoneNumberChanged)
        {
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
                ThrowIdentityErrors(result);
        }

        await transaction.CommitAsync(cancellationToken);

        var roles = await _userManager.GetRolesAsync(user);

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = roles.ToArray()
        };
    }

    public async Task<IReadOnlyCollection<UserDto>> GetUsersAsync(
        CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();

        // First query: Get tenant users.
        var users = await _context.Users
            .AsNoTracking()
            .Where(x =>
                x.TenantId == tenantId &&
                !x.IsSystem &&
                !x.IsDeleted)
            .OrderBy(x => x.UserName)
            .ToListAsync(cancellationToken);

        if (users.Count == 0)
            return Array.Empty<UserDto>();

        var userIds = users
            .Select(x => x.Id)
            .ToArray();

        // Second query: Get roles assigned to these users.
        var userRoles = await (
            from userRole in _context.UserRoles.AsNoTracking()
            join role in _context.Roles.AsNoTracking()
                on userRole.RoleId equals role.Id
            where userIds.Contains(userRole.UserId)
                  && role.TenantId == tenantId
                  && !role.IsDeleted
            select new
            {
                userRole.UserId,
                RoleName = role.Name!
            })
            .ToListAsync(cancellationToken);

        // Group roles by user ID.
        var rolesByUserId = userRoles
            .GroupBy(x => x.UserId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyCollection<string>)group
                    .Select(x => x.RoleName)
                    .ToArray());

        // Map users to DTOs.
        return users.Select(user => new UserDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = rolesByUserId.TryGetValue(user.Id, out var roles)
                ? roles
                : Array.Empty<string>()
        }).ToArray();
    }

    public async Task<UserDto> GetUserByIdAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();

        Guard.AgainstInvalidId(userId, nameof(userId));

        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Id == userId
                     && x.TenantId == tenantId
                     && !x.IsSystem
                     && !x.IsDeleted,
                cancellationToken);

        if (user is null)
            throw new NotFoundException("User not found.");

        var roles = await _userManager.GetRolesAsync(user);

        return new UserDto
        {
            Id = user.Id,
            UserName = user.UserName!,
            Email = user.Email!,
            PhoneNumber = user.PhoneNumber,
            IsActive = user.IsActive,
            Roles = roles.ToArray()
        };
    }

    public async Task ActivateUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetTenantUserAsync(userId, cancellationToken);

        if (user.IsActive)
            return;

        user.IsActive = true;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);
    }

    public async Task DeactivateUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetTenantUserAsync(userId, cancellationToken);

        if (!user.IsActive)
            return;

        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);
    }

    public async Task DeleteUserAsync(
        int userId,
        CancellationToken cancellationToken = default)
    {
        var user = await GetTenantUserAsync(userId, cancellationToken);

        user.IsDeleted = true;
        user.IsActive = false;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);
    }

    public async Task AssignRolesAsync(
        int userId,
        AssignRolesDto request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();

        var user = await GetTenantUserAsync(userId, cancellationToken);

        var roles = await _context.Roles
            .Where(x =>
                request.RoleIds.Contains(x.Id) &&
                x.TenantId == tenantId &&
                x.IsActive &&
                !x.IsDeleted)
            .ToListAsync(cancellationToken);

        if (roles.Count != request.RoleIds.Count)
            throw new NotFoundException(
                "One or more roles were not found or are unavailable.");

        var existingRoleNames = await _userManager.GetRolesAsync(user);

        var rolesToAssign = roles
            .Where(x => !existingRoleNames.Contains(x.Name!))
            .Select(x => x.Name!)
            .ToList();

        if (rolesToAssign.Count == 0)
            return;

        var result = await _userManager.AddToRolesAsync(user, rolesToAssign);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);
    }

    public async Task RemoveRolesAsync(
        int userId,
        RemoveRolesDto request,
        CancellationToken cancellationToken = default)
    {
        var tenantId = GetRequiredTenantId();

        var user = await GetTenantUserAsync(userId, cancellationToken);

        var roles = await _context.Roles
            .Where(x =>
                request.RoleIds.Contains(x.Id) &&
                x.TenantId == tenantId)
            .ToListAsync(cancellationToken);

        if (roles.Count != request.RoleIds.Count)
            throw new NotFoundException("One or more roles were not found.");

        var existingRoleNames = await _userManager.GetRolesAsync(user);

        var rolesToRemove = roles
            .Where(x => existingRoleNames.Contains(x.Name!))
            .Select(x => x.Name!)
            .ToList();

        if (rolesToRemove.Count == 0)
            return;

        var result = await _userManager.RemoveFromRolesAsync(
            user,
            rolesToRemove);

        if (!result.Succeeded)
            ThrowIdentityErrors(result);
    }

    private async Task<ApplicationUser> GetTenantUserAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var tenantId = GetRequiredTenantId();

        Guard.AgainstInvalidId(userId, nameof(userId));

        var user = await _context.Users
            .FirstOrDefaultAsync(
                x => x.Id == userId
                     && x.TenantId == tenantId
                     && !x.IsSystem
                     && !x.IsDeleted,
                cancellationToken);

        if (user is null)
            throw new NotFoundException("User not found.");

        return user;
    }

    private static void ThrowIdentityErrors(IdentityResult result)
    {
        var errors = result.Errors.ToList();

        if (errors.Any(e =>
            e.Code is "DuplicateUserName" or "DuplicateEmail"))
        {
            throw new ConflictException(
                string.Join("; ", errors.Select(e => e.Description)));
        }

        throw new DomainException(
            string.Join("; ", errors.Select(e => e.Description)));
    }

    private int GetRequiredTenantId()
    {
        if (!_currentUser.IsAuthenticated || !_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException(
                "Authenticated tenant is required.");

        return _currentUser.TenantId.Value;
    }
}

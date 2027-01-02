using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Application.Features.Authentication.Interfaces;
using SmartCount.Application.Features.Companies.Interfaces;
using SmartCount.Application.Features.Roles.Interfaces;
using SmartCount.Application.Features.Users.Interfaces;
using SmartCount.Infrastructure.Authorization;
using SmartCount.Infrastructure.Identity;
using SmartCount.Infrastructure.Persistence;
using SmartCount.Infrastructure.Persistence.Repositories;
using SmartCount.Infrastructure.Persistence.Seeders;
using SmartCount.Infrastructure.Security;

namespace SmartCount.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services,IConfiguration configuration)
    {
        // Database
        var connectionString = configuration.GetConnectionString("DefaultConnection");

        services.AddDbContext<SmartCountContext>(options => options.UseSqlServer(connectionString));

        // Identity
        services.AddIdentityCore<ApplicationUser>().AddRoles<ApplicationRole>().AddEntityFrameworkStores<SmartCountContext>();

        // JWT Settings
        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        // Authentication Services
        services.AddScoped<IIdentityService, IdentityService>();

        services.AddScoped<ITokenService, TokenService>();

        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IPermissionService, PermissionService>();

        services.AddScoped<IRoleService, RoleService>();

        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IUserValidationService, UserValidationService>();

        services.AddScoped<ICompanyRepository, CompanyRepository>();



        services.AddScoped(typeof(IRepository<>), typeof(GenericRepository<>));

        services.AddScoped<SystemSeeder>();


        return services;
    }

    public static async Task MigrateDatabaseAsync(this IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<SmartCountContext>();

        await dbContext.Database.MigrateAsync();
    }


}
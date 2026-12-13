
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SmartCount.Application.Features.Authentication.Services;
using SmartCount.Application.Features.Authentication.Interfaces;


namespace SmartCount.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);

        services.AddScoped<IAuthenticationService, AuthenticationService>();

        return services;
    }
}

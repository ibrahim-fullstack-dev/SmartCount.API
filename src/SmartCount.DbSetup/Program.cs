
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SmartCount.Infrastructure;
using SmartCount.Infrastructure.Persistence.Seeders;

var configuration = new ConfigurationBuilder().SetBasePath(AppContext.BaseDirectory).AddJsonFile("appsettings.json", optional: true).AddUserSecrets<Program>(optional: true).AddEnvironmentVariables().Build();


// 1. Read Admin Settings.
var email = configuration["PlatformAdmin:Email"];
var password = configuration["PlatformAdmin:Password"];

if (string.IsNullOrWhiteSpace(email))
    throw new InvalidOperationException("Platform Admin email is required.");

if (string.IsNullOrWhiteSpace(password))
    throw new InvalidOperationException("Platform Admin password is required.");

// 2. Register Services.
var services = new ServiceCollection();

services.AddSingleton<IConfiguration>(configuration);
services.AddInfrastructure(configuration);

await using var serviceProvider = services.BuildServiceProvider();

// 3. Apply Database Migrations.
await serviceProvider.MigrateDatabaseAsync();

// 4. Seed System Data and Create Initial Platform Admin.
await using var scope = serviceProvider.CreateAsyncScope();

var systemSeeder = scope.ServiceProvider.GetRequiredService<SystemSeeder>();

await systemSeeder.SeedAsync(email, password);

Console.WriteLine("Database setup completed successfully.");

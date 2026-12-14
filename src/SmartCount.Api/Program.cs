
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using SmartCount.Api.Authorization;
using SmartCount.Api.ExceptionHandling;
using SmartCount.Api.Services;
using SmartCount.Application;
using SmartCount.Application.Common.Interfaces;
using SmartCount.Infrastructure;
using System.Security.Claims;
using System.Text;

// Builder: Prepare the application and register services.
var builder = WebApplication.CreateBuilder(args);

// Register application services.
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddExceptionHandler<ApiExceptionHandler>();
builder.Services.AddProblemDetails();

// JWT Settings.
var jwtSettings = builder.Configuration.GetSection("Jwt");

var secretKey = jwtSettings["SecretKey"] ?? throw new InvalidOperationException("JWT SecretKey is missing.");

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings["Issuer"],

            ValidateAudience = true,
            ValidAudience = jwtSettings["Audience"],

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(secretKey)),

            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdClaim =
                    context.Principal?.FindFirst(ClaimTypes.NameIdentifier)
                    ?? context.Principal?.FindFirst("sub");

                if (userIdClaim == null ||
                    !int.TryParse(userIdClaim.Value, out var userId))
                {
                    context.Fail("Invalid user token.");
                    return;
                }

                var userValidationService =
                    context.HttpContext.RequestServices
                        .GetRequiredService<IUserValidationService>();

                var isActive = await userValidationService.IsUserActiveAsync(
                    userId,
                    context.HttpContext.RequestAborted);

                if (!isActive)
                {
                    context.Fail("User account is inactive or deleted.");
                }
            }
        };
    });

// Authorization.
builder.Services.AddAuthorization();

builder.Services.AddScoped<IAuthorizationHandler,PermissionAuthorizationHandler>();

builder.Services.AddSingleton<IAuthorizationPolicyProvider,PermissionPolicyProvider>();

// Current User.
builder.Services.AddHttpContextAccessor();

builder.Services.AddScoped<ICurrentUser, CurrentUser>();

// Swagger.
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    // Define OpenAPI document.
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "SmartCount API",
        Version = "v1",
        Description = "SmartCount Accounting SaaS API"
    });

    // JWT Bearer Authentication.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Enter your JWT Access Token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// Controllers.
builder.Services.AddControllers();

// Build the application.
var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/swagger/v1/swagger.json",
            "SmartCount API V1");
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Run the application.
app.Run();

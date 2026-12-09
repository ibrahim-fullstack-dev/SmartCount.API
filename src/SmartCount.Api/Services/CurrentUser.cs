using System.Security.Claims;
using SmartCount.Application.Common.Interfaces;

namespace SmartCount.Api.Services;

public class CurrentUser : ICurrentUser
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CurrentUser(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    private ClaimsPrincipal? User => _httpContextAccessor.HttpContext?.User;

    public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;

    public int? UserId => int.TryParse(User?.FindFirstValue(ClaimTypes.NameIdentifier),out int userId)? userId: null;

    public int? TenantId =>int.TryParse(User?.FindFirstValue("tenant_id"),out int tenantId)? tenantId: null;
}
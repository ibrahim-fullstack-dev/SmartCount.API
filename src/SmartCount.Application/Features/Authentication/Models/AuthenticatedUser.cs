namespace SmartCount.Application.Features.Authentication.Models;

public record AuthenticatedUser(int Id,string Email,int? TenantId);
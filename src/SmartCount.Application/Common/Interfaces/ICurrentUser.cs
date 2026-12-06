namespace SmartCount.Application.Common.Interfaces;

public interface ICurrentUser
{
    int? UserId { get; }

    int? TenantId { get; }

    bool IsAuthenticated { get; }
}
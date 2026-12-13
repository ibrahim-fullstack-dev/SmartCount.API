namespace SmartCount.Application.Common.Interfaces;

public interface IPermissionService
{
    Task<IReadOnlyCollection<string>> GetCurrentUserPermissionsAsync(CancellationToken cancellationToken = default);
}
namespace SmartCount.Application.Common.Interfaces;

public interface IUserValidationService
{
    Task<bool> IsUserActiveAsync(int userId, CancellationToken cancellationToken = default);
}
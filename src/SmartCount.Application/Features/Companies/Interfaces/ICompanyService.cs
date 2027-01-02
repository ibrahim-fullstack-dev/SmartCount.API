using SmartCount.Application.Features.Companies.DTOs;

namespace SmartCount.Application.Features.Companies.Interfaces;

public interface ICompanyService
{
    Task CreateAsync(CreateCompanyDto request,CancellationToken cancellationToken = default);

    Task<CompanyDto?> GetByIdAsync(int id,CancellationToken cancellationToken = default);

    Task<IReadOnlyCollection<CompanyDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(int id,UpdateCompanyDto request,CancellationToken cancellationToken = default);

    Task ChangeDefaultCurrencyAsync(int id,int currencyId,CancellationToken cancellationToken = default);

    Task ActivateAsync(int id,CancellationToken cancellationToken = default);

    Task DeactivateAsync(int id,CancellationToken cancellationToken = default);

    Task DeleteAsync(int id,CancellationToken cancellationToken = default);
}
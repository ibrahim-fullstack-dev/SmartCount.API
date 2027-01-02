using SmartCount.Application.Common.Interfaces;
using SmartCount.Application.Features.Companies.DTOs;
using SmartCount.Application.Features.Companies.Interfaces;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Application.Features.Companies;

public class CompanyService : ICompanyService
{
    private readonly ICompanyRepository _companyRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUser _currentUser;

    public CompanyService(ICompanyRepository companyRepository,IUnitOfWork unitOfWork,ICurrentUser currentUser)
    {
        _companyRepository = companyRepository;
        _unitOfWork = unitOfWork;
        _currentUser = currentUser;
    }

    public async Task CreateAsync(CreateCompanyDto request,CancellationToken cancellationToken = default)
    {
        if (!_currentUser.TenantId.HasValue)
            throw new UnauthorizedAccessException("Tenant context is required.");

        Company company = Company.Create(_currentUser.TenantId.Value, request.Name,request.DefaultCurrencyId,request.Address,request.RegistrationNumber,request.TaxNumber);

        await _companyRepository.AddAsync(company, cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);

    }

    public async Task<CompanyDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        Company? company = await _companyRepository.GetByIdAsync(id, cancellationToken);

        if (company is null)
            return null;

        return new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            DefaultCurrencyId = company.DefaultCurrencyId,
            Address = company.Address,
            RegistrationNumber = company.RegistrationNumber,
            TaxNumber = company.TaxNumber,
            IsActive = company.IsActive
        };

    }

    public async Task<IReadOnlyCollection<CompanyDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyCollection<Company> companies = await _companyRepository.GetAllAsync(cancellationToken);

        return companies.Select(MapToDto).ToList();
    }

    public async Task UpdateAsync(int id,UpdateCompanyDto request,CancellationToken cancellationToken = default)
    {
        Company company = await GetCompanyOrThrowAsync(id, cancellationToken);

        company.UpdateDetails(request.Name,request.Address,request.RegistrationNumber,request.TaxNumber);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ChangeDefaultCurrencyAsync(int id,int currencyId,CancellationToken cancellationToken = default)
    {
        Company company = await GetCompanyOrThrowAsync(id, cancellationToken);

        company.ChangeDefaultCurrency(currencyId);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAsync(int id,CancellationToken cancellationToken = default)
    {
        Company company = await GetCompanyOrThrowAsync(id, cancellationToken);

        company.Activate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAsync(int id,CancellationToken cancellationToken = default)
    {
        Company company = await GetCompanyOrThrowAsync(id, cancellationToken);

        company.Deactivate();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id,CancellationToken cancellationToken = default)
    {
        Company company = await GetCompanyOrThrowAsync(id, cancellationToken);

        company.Delete();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task<Company> GetCompanyOrThrowAsync(int id,CancellationToken cancellationToken)
    {
        return await _companyRepository.GetByIdAsync(id, cancellationToken) ?? throw new KeyNotFoundException($"Company with ID {id} was not found.");
    }

    private static CompanyDto MapToDto(Company company)
    {
        return new CompanyDto
        {
            Id = company.Id,
            Name = company.Name,
            DefaultCurrencyId = company.DefaultCurrencyId,
            Address = company.Address,
            RegistrationNumber = company.RegistrationNumber,
            TaxNumber = company.TaxNumber,
            IsActive = company.IsActive
        };
    }
}
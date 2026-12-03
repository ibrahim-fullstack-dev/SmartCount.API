
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Organization;

public class Company : AuditableEntity
{
    public int TenantId { get; private set; }

    public int DefaultCurrencyId { get; private set; }

    public string Name { get; private set; } = null!;

    public string? Address { get; private set; }

    public string? RegistrationNumber { get; private set; }

    public string? TaxNumber { get; private set; }

    public bool IsActive { get; private set; }

    private Company() { }

    private Company(int tenantId,string name,int defaultCurrencyId,string? address,string? registrationNumber,string? taxNumber)
    {
        Guard.AgainstInvalidId(tenantId,nameof(tenantId));
        Guard.AgainstInvalidId(defaultCurrencyId, nameof(defaultCurrencyId));

        TenantId = tenantId;
        DefaultCurrencyId = defaultCurrencyId;

        Name = Guard.ValidateRequiredText(name, 80,nameof(Name));

        Address = Guard.ValidateRequiredText(address, 250,nameof(Address));
        RegistrationNumber = Guard.ValidateRequiredText(registrationNumber, 36, nameof(RegistrationNumber));
        TaxNumber = Guard.ValidateRequiredText(taxNumber, 36, nameof(TaxNumber));

        IsActive = true;
    }

    public static Company Create(int tenantId,string name,int defaultCurrencyId,string? address = null,string? registrationNumber = null,string? taxNumber = null)
    {

        return new Company(tenantId,name,defaultCurrencyId,address,registrationNumber,taxNumber);
    }

    public void UpdateDetails(string name,string? address,string? registrationNumber,string? taxNumber)
    {
        Name = Guard.ValidateRequiredText(name, 80, nameof(Name));

        Address = Guard.ValidateOptionalText(address, 250, nameof(Address));
        RegistrationNumber = Guard.ValidateOptionalText(registrationNumber, 36, nameof(RegistrationNumber));
        TaxNumber = Guard.ValidateOptionalText(taxNumber, 36, nameof(TaxNumber));
    }

    public void ChangeDefaultCurrency(int currencyId)
    {
        Guard.AgainstInvalidId(currencyId, nameof(DefaultCurrencyId));

        DefaultCurrencyId = currencyId;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

}

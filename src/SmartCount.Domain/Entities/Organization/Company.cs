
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

        Name = ValidateRequiredText(name, nameof(Name), 80);

        Address = ValidateOptionalText(address, nameof(Address), 250);
        RegistrationNumber = ValidateOptionalText(registrationNumber, nameof(RegistrationNumber), 36);
        TaxNumber = ValidateOptionalText(taxNumber, nameof(TaxNumber), 36);

        IsActive = true;
    }

    public static Company Create(int tenantId,string name,int defaultCurrencyId,string? address = null,string? registrationNumber = null,string? taxNumber = null)
    {

        return new Company(tenantId,name,defaultCurrencyId,address,registrationNumber,taxNumber);
    }

    public void UpdateDetails(string name,string? address,string? registrationNumber,string? taxNumber)
    {
        Name = ValidateRequiredText(name, nameof(Name), 80);

        Address = ValidateOptionalText(address, nameof(Address), 250);
        RegistrationNumber = ValidateOptionalText(registrationNumber, nameof(RegistrationNumber), 36);
        TaxNumber = ValidateOptionalText(taxNumber, nameof(TaxNumber), 36);
    }

    public void ChangeDefaultCurrency(int currencyId)
    {
        Guard.AgainstInvalidId(currencyId, nameof(DefaultCurrencyId));

        DefaultCurrencyId = currencyId;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string? ValidateOptionalText(string? value,string propertyName,int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }
}

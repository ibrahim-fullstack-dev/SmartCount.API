using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Clients;

public class Client : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? TaxNumber { get; private set; }

    private Client() { }

    private Client(int companyId,string name,string? address,string? email,string? phone,string? taxNumber)
    {
        CompanyId = companyId;
        Name = name;
        Address = address;
        Email = email;
        Phone = phone;
        TaxNumber = taxNumber;
    }

    public static Client Create(int companyId,string name,string? address = null,string? email = null,string? phone = null,string? taxNumber = null)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        name = ValidateRequiredText(name, nameof(Name), 120);
        address = ValidateOptionalText(address, nameof(Address), 250);
        email = ValidateEmail(email);
        phone = ValidateOptionalText(phone, nameof(Phone), 30);
        taxNumber = ValidateOptionalText(taxNumber, nameof(TaxNumber), 36);

        return new Client(
            companyId, name, address, email, phone, taxNumber);
    }

    public void UpdateDetails(string name,string? address,string? email,string? phone,string? taxNumber)
    {
        name = ValidateRequiredText(name, nameof(Name), 120);
        address = ValidateOptionalText(address, nameof(Address), 250);
        email = ValidateEmail(email);
        phone = ValidateOptionalText(phone, nameof(Phone), 30);
        taxNumber = ValidateOptionalText(taxNumber, nameof(TaxNumber), 36);

        Name = name;
        Address = address;
        Email = email;
        Phone = phone;
        TaxNumber = taxNumber;
    }

    private static string ValidateRequiredText(string value, string propertyName, int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string? ValidateOptionalText(string? value, string propertyName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string? ValidateEmail(string? email)
    {
        email = ValidateOptionalText(email, nameof(Email), 254);

        Guard.AgainstInvalidEmail(email, nameof(Email));

        return email;
    }
}

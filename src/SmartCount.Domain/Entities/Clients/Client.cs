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

        name = Guard.ValidateRequiredText(name, 120,nameof(Name) );

        address = Guard.ValidateOptionalText(address, 250,nameof(Address) );

        email = Guard.ValidateOptionalText(email, 36, nameof(Email));
        Guard.AgainstInvalidEmail(email, nameof(email));

        phone = Guard.ValidateOptionalText(phone, 30, nameof(Phone) );
        taxNumber = Guard.ValidateOptionalText(taxNumber, 36, nameof(TaxNumber));

        return new Client(companyId, name, address, email, phone, taxNumber);
    }

    public void UpdateDetails(string name,string? address,string? email,string? phone,string? taxNumber)
    {
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));

        address = Guard.ValidateOptionalText(address, 250, nameof(Address));

        email = Guard.ValidateOptionalText(email, 36, nameof(Email));
        Guard.AgainstInvalidEmail(email, nameof(email));

        phone = Guard.ValidateOptionalText(phone, 30, nameof(Phone));
        taxNumber = Guard.ValidateOptionalText(taxNumber, 36, nameof(TaxNumber));

        Name = name;
        Address = address;
        Email = email;
        Phone = phone;
        TaxNumber = taxNumber;
    }

}

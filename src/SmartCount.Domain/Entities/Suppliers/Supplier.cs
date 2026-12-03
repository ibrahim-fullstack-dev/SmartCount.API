
using System.Net.Mail;
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Domain.Entities.Suppliers;

public class Supplier : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Name { get; private set; } = null!;
    public string? Address { get; private set; }
    public string? Email { get; private set; }
    public string? Phone { get; private set; }
    public string? TaxNumber { get; private set; }

    public bool IsActive { get; private set; }

    // Navigation Property
    public Company Company { get; private set; } = null!;

    private Supplier() { }

    private Supplier(int companyId,string name,string? address,string? email,string? phone,string? taxNumber)
    {
        CompanyId = companyId;
        Name = name;
        Address = address;
        Email = email;
        Phone = phone;
        TaxNumber = taxNumber;
        IsActive = true;
    }

    public static Supplier Create(int companyId,string name,string? address,string? email,string? phone,string? taxNumber)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        address = Guard.ValidateOptionalText(
            address, 500, nameof(Address));

         Guard.AgainstInvalidEmail(email, nameof(email));

        phone = Guard.ValidateOptionalText(
            phone, 24, nameof(Phone));

        taxNumber = Guard.ValidateOptionalText(
            taxNumber, 36, nameof(TaxNumber));

        return new Supplier(companyId,name,address,email,phone,taxNumber);
    }

    public void UpdateDetails(string name,string? address,string? email,string? phone,string? taxNumber)
    {
        Name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        Address = Guard.ValidateOptionalText(
            address, 500, nameof(Address));

        Email = Guard.ValidateRequiredText(
            email, 120, nameof(Name));

        Guard.AgainstInvalidEmail(Email, nameof(email));


       Phone = Guard.ValidateOptionalText(
            phone, 24, nameof(Phone));

        TaxNumber = Guard.ValidateOptionalText(
            taxNumber, 36, nameof(TaxNumber));
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

}

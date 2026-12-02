
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Domain.Entities.Taxation;

public class TaxRate : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public decimal Rate { get; private set; }

    public bool IsActive { get; private set; }

    public Company Company { get; private set; } = null!;

    private TaxRate() { }

    private TaxRate(int companyId, string name, decimal rate)
    {
        CompanyId = companyId;
        Name = name;
        Rate = rate;
        IsActive = true;
    }

    public static TaxRate Create(int companyId,string name,decimal rate)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        Guard.AgainstOutOfRange(
            rate, 0m, 100m, nameof(Rate));

        return new TaxRate(companyId, name, rate);
    }

    public void UpdateDetails(string name, decimal rate)
    {
        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        Guard.AgainstOutOfRange(
            rate, 0m, 100m, nameof(Rate));

        Name = name;
        Rate = rate;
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

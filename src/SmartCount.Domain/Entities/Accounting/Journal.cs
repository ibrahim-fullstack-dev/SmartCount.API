
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Domain.Entities.Accounting;

public class Journal : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    public bool IsActive { get; private set; }

    public Company Company { get; private set; } = null!;

    private Journal() { }

    private Journal(int companyId, string code, string name)
    {
        CompanyId = companyId;
        Code = code;
        Name = name;
        IsActive = true;
    }

    public static Journal Create(int companyId,string code,string name)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        code = Guard.ValidateRequiredText(
            code, 9, nameof(Code));

        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        return new Journal(companyId, code, name);
    }

    public void UpdateName(string name)
    {
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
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

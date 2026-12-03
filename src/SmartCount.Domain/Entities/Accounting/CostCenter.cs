
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Domain.Entities.Accounting;

public class CostCenter : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    public Company Company { get; private set; } = null!;

    private CostCenter() { }

    private CostCenter(int companyId, string code, string name)
    {
        CompanyId = companyId;
        Code = code;
        Name = name;
    }

    public static CostCenter Create(int companyId, string code, string name)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        code = Guard.ValidateCode(code, 9, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));

        return new CostCenter(companyId, code, name);
    }

    public void UpdateName(string name)
    {
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
    }

}

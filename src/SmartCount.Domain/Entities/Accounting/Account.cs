
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Accounting;

public class Account : AuditableEntity
{
    public int CompanyId { get; private set; }

    public int AccountGroupId { get; private set; }

    public string Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    public AccountGroup AccountGroup { get; private set; } = null!;

    private Account()
    {
    }

    private Account(int companyId,int accountGroupId,string code,string name,string? description)
    {
        CompanyId = companyId;
        AccountGroupId = accountGroupId;
        Code = code;
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Account Create(int companyId,int accountGroupId,string code,string name,string? description = null)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(accountGroupId, nameof(accountGroupId));

        code = Guard.ValidateCode(code,  36, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        description = Guard.ValidateOptionalText(description, 500, nameof(Description));

        return new Account(companyId, accountGroupId, code, name, description);
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        Description = Guard.ValidateOptionalText(description, 500, nameof(Description));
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

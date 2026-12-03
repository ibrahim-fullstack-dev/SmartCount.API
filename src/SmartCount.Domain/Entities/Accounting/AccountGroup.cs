
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Accounting;

public class AccountGroup : AuditableEntity
{
    public int CompanyId { get; private set; }

    public int AccountTypeId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Code { get; private set; } = null!;

    public int? ParentGroupId { get; private set; }

    private AccountGroup()
    {
    }

    private AccountGroup(int companyId,int accountTypeId,int? parentGroupId,string code,string name)
    {
        CompanyId = companyId;
        AccountTypeId = accountTypeId;
        ParentGroupId = parentGroupId;
        Code = code;
        Name = name;
    }

    public static AccountGroup Create(int companyId,int accountTypeId,int? parentGroupId,string code,string name)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(accountTypeId, nameof(accountTypeId));

        if (parentGroupId.HasValue)
        {
            Guard.AgainstInvalidId(
                parentGroupId.Value,
                nameof(parentGroupId));
        }

        code = Guard.ValidateCode(code, 36, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));

        return new AccountGroup( companyId, accountTypeId, parentGroupId, code, name);
    }

    public void Update(int accountTypeId,int? parentGroupId,string name)
    {
        Guard.AgainstInvalidId(accountTypeId, nameof(accountTypeId));

        if (parentGroupId.HasValue)
        {
            Guard.AgainstInvalidId(
                parentGroupId.Value,
                nameof(parentGroupId));
        }

        AccountTypeId = accountTypeId;
        ParentGroupId = parentGroupId;
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
    }

}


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

        code = ValidateRequiredText(code, nameof(Code), 36);
        name = ValidateRequiredText(name, nameof(Name), 120);
        description = ValidateOptionalText(description, nameof(Description), 500);

        return new Account(companyId,accountGroupId,code,name,description);
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = ValidateRequiredText(name, nameof(Name), 120);
        Description = ValidateOptionalText(description, nameof(Description), 500);
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }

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

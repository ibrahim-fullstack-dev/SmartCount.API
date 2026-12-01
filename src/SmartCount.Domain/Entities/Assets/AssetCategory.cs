
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Assets;

public class AssetCategory : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Name { get; private set; } = null!;

    public int AssetAccountId { get; private set; }

    public int ExpenseAccountId { get; private set; }

    public int DepreciationAccountId { get; private set; }

    public DepreciationMethod DepreciationMethod { get; private set; }

    public int UsefulLifeMonths { get; private set; }

    // Navigation Properties
    public Account AssetAccount { get; private set; } = null!;

    public Account ExpenseAccount { get; private set; } = null!;

    public Account DepreciationAccount { get; private set; } = null!;

    private AssetCategory()
    {
    }

    private AssetCategory(int companyId,string name,int assetAccountId,int expenseAccountId,int depreciationAccountId,DepreciationMethod depreciationMethod,int usefulLifeMonths)
    {
        CompanyId = companyId;
        Name = name;
        AssetAccountId = assetAccountId;
        ExpenseAccountId = expenseAccountId;
        DepreciationAccountId = depreciationAccountId;
        DepreciationMethod = depreciationMethod;
        UsefulLifeMonths = usefulLifeMonths;
    }

    public static AssetCategory Create(int companyId,string name,int assetAccountId,int expenseAccountId,int depreciationAccountId,DepreciationMethod depreciationMethod,int usefulLifeMonths)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(assetAccountId, nameof(assetAccountId));
        Guard.AgainstInvalidId(expenseAccountId, nameof(expenseAccountId));
        Guard.AgainstInvalidId(depreciationAccountId, nameof(depreciationAccountId));

        name = ValidateName(name);

        ValidateDepreciationMethod(depreciationMethod);
        Guard.AgainstPositiveNumber(usefulLifeMonths, nameof(usefulLifeMonths));

        return new AssetCategory(companyId,name,assetAccountId,expenseAccountId,depreciationAccountId,depreciationMethod,usefulLifeMonths);
    }

    public void Update(string name,int assetAccountId,int expenseAccountId,int depreciationAccountId,DepreciationMethod depreciationMethod,int usefulLifeMonths)
    {
        Guard.AgainstInvalidId(assetAccountId, nameof(assetAccountId));
        Guard.AgainstInvalidId(expenseAccountId, nameof(expenseAccountId));
        Guard.AgainstInvalidId(depreciationAccountId, nameof(depreciationAccountId));

        name = ValidateName(name);

        ValidateDepreciationMethod(depreciationMethod);
        Guard.AgainstPositiveNumber(usefulLifeMonths, nameof(usefulLifeMonths));

        Name = name;
        AssetAccountId = assetAccountId;
        ExpenseAccountId = expenseAccountId;
        DepreciationAccountId = depreciationAccountId;
        DepreciationMethod = depreciationMethod;
        UsefulLifeMonths = usefulLifeMonths;
    }

    private static string ValidateName(string name)
    {
        Guard.AgainstNullOrWhiteSpace(name, nameof(Name));

        name = name.Trim();

        Guard.AgainstMaxLength(name, 120, nameof(Name));

        return name;
    }

    private static void ValidateDepreciationMethod(DepreciationMethod depreciationMethod)
    {
        if (!Enum.IsDefined(depreciationMethod))
        {
            throw new ArgumentOutOfRangeException(
                nameof(depreciationMethod));
        }
    }

}

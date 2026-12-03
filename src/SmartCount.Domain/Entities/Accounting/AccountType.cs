
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Accounting;

public class AccountType : AuditableEntity
{
    public int? CompanyId { get; private set; }

    public string Code { get; private set; } = null!;

    public string NameAr { get; private set; } = null!;

    public string NameEn { get; private set; } = null!;

    public NormalBalance NormalBalance { get; private set; }

    public FinancialStatement FinancialStatement { get; private set; }

    public bool IsSystem { get; private set; }

    public bool IsActive { get; private set; }

    private AccountType()
    {
    }

    private AccountType(int? companyId,string code,string nameAr,string nameEn,NormalBalance normalBalance,FinancialStatement financialStatement,bool isSystem)
    {
        CompanyId = companyId;
        Code = code;
        NameAr = nameAr;
        NameEn = nameEn;
        NormalBalance = normalBalance;
        FinancialStatement = financialStatement;
        IsSystem = isSystem;
        IsActive = true;
    }

    public static AccountType CreateSystem(string code,string nameAr,string nameEn,NormalBalance normalBalance,FinancialStatement financialStatement)
    {
        return Create(null,code,nameAr,nameEn,normalBalance,financialStatement,true);
    }

    public static AccountType CreateCustom(int companyId,string code,string nameAr,string nameEn,NormalBalance normalBalance,FinancialStatement financialStatement)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        return Create(companyId,code,nameAr,nameEn,normalBalance,financialStatement,false);
    }

    public void UpdateDetails(string nameAr, string nameEn)
    {
        EnsureCustom();

        NameAr = Guard.ValidateRequiredText(nameAr, 120, nameof(NameAr));
        NameEn = Guard.ValidateRequiredText(nameEn, 120, nameof(NameEn));
    }

    public void ChangeClassification(NormalBalance normalBalance,FinancialStatement financialStatement)
    {
        EnsureCustom();

        NormalBalance = ValidateNormalBalance(normalBalance);
        FinancialStatement = ValidateFinancialStatement(financialStatement);
    }

    public void Activate()
    {
        EnsureCustom();
        IsActive = true;
    }

    public void Deactivate()
    {
        EnsureCustom();
        IsActive = false;
    }

    private static AccountType Create(int? companyId,string code,string nameAr,string nameEn,NormalBalance normalBalance,FinancialStatement financialStatement,bool isSystem)
    {
        code = Guard.ValidateCode(code, 9, nameof(Code));
        nameAr = Guard.ValidateRequiredText(nameAr, 120, nameof(NameAr));
        nameEn = Guard.ValidateRequiredText(nameEn, 120, nameof(NameEn));
        normalBalance = ValidateNormalBalance(normalBalance);
        financialStatement = ValidateFinancialStatement(financialStatement);

        return new AccountType(companyId,code,nameAr,nameEn,normalBalance,financialStatement,isSystem);
    }

    private void EnsureCustom()
    {
        if (IsSystem)
        {
            throw new InvalidOperationException(
                "System account types cannot be modified.");
        }
    }

    private static NormalBalance ValidateNormalBalance(NormalBalance normalBalance)
    {
        if (!Enum.IsDefined(normalBalance))
        {
            throw new ArgumentOutOfRangeException(nameof(normalBalance));
        }

        return normalBalance;
    }

    private static FinancialStatement ValidateFinancialStatement(FinancialStatement financialStatement)
    {
        if (!Enum.IsDefined(financialStatement))
        {
            throw new ArgumentOutOfRangeException(
                nameof(financialStatement));
        }

        return financialStatement;
    }
}

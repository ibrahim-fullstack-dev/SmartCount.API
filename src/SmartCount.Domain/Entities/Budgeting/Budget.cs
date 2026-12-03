
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.Accounting;


namespace SmartCount.Domain.Entities.Budgeting;

public class Budget : AuditableEntity
{
    public int CompanyId { get; private set; }

    public int FiscalYearId { get; private set; }

    public string Name { get; private set; } = null!;

    public Company Company { get; private set; } = null!;

    public FiscalYear FiscalYear { get; private set; } = null!;

    public ICollection<BudgetLine> BudgetLines { get; private set; } = new List<BudgetLine>();

    private Budget()
    {
    }

    private Budget(int companyId,int fiscalYearId,string name)
    {
        CompanyId = companyId;
        FiscalYearId = fiscalYearId;
        Name = name;
    }

    public static Budget Create(int companyId,int fiscalYearId,string name)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(fiscalYearId, nameof(fiscalYearId));

        name = Guard.ValidateRequiredText(name, 120, nameof(Name));

        return new Budget(companyId, fiscalYearId, name);
    }

    public void UpdateName(string name)
    {
        Name = Guard.ValidateRequiredText(name, 120, nameof(name));

    }

}

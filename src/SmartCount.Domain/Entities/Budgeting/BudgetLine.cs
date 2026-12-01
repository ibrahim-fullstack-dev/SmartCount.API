
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Budgeting;

public class BudgetLine : AuditableEntity
{
    public int BudgetId { get; private set; }

    public int AccountId { get; private set; }

    public int AccountingPeriodId { get; private set; }

    public decimal Amount { get; private set; }

    public Budget Budget { get; private set; } = null!;

    public Account Account { get; private set; } = null!;

    public AccountingPeriod AccountingPeriod { get; private set; } = null!;

    private BudgetLine()
    {
    }

    private BudgetLine(int budgetId,int accountId,int accountingPeriodId,decimal amount)
    {
        BudgetId = budgetId;
        AccountId = accountId;
        AccountingPeriodId = accountingPeriodId;
        Amount = amount;
    }

    public static BudgetLine Create(int budgetId,int accountId,int accountingPeriodId,decimal amount)
    {
        Guard.AgainstInvalidId(budgetId, nameof(budgetId));
        Guard.AgainstInvalidId(accountId, nameof(accountId));
        Guard.AgainstInvalidId(accountingPeriodId, nameof(accountingPeriodId));

        Guard.AgainstNegativeNumber(amount, nameof(amount));

        return new BudgetLine(budgetId,accountId,accountingPeriodId,amount);
    }

    public void UpdateAmount(decimal amount)
    {
        Guard.AgainstNegativeNumber(amount, nameof(amount));

        Amount = amount;
    }
}

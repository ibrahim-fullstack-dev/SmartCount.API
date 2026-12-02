
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Accounting;

public class JournalLine : AuditableEntity
{
    public int JournalEntryId { get; private set; }
    public int AccountId { get; private set; }

    public int? CostCenterId { get; private set; }
    public int? ProjectId { get; private set; }
    public int? TaxRateId { get; private set; }

    public string Description { get; private set; } = null!;

    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }

    public JournalEntry JournalEntry { get; private set; } = null!;
    public Account Account { get; private set; } = null!;
    public CostCenter? CostCenter { get; private set; }

    private JournalLine() { }

    private JournalLine(int journalEntryId,int accountId,int? costCenterId,int? projectId,int? taxRateId,string description,decimal debit,decimal credit)
    {
        JournalEntryId = journalEntryId;
        AccountId = accountId;
        CostCenterId = costCenterId;
        ProjectId = projectId;
        TaxRateId = taxRateId;
        Description = description;
        Debit = debit;
        Credit = credit;
    }

    public static JournalLine Create(int journalEntryId,int accountId,int? costCenterId,int? projectId,int? taxRateId,string description,decimal debit,decimal credit)
    {
        Guard.AgainstInvalidId(
            journalEntryId, nameof(journalEntryId));

        Guard.AgainstInvalidId(
            accountId, nameof(accountId));

        ValidateOptionalId(costCenterId, nameof(costCenterId));
        ValidateOptionalId(projectId, nameof(projectId));
        ValidateOptionalId(taxRateId, nameof(taxRateId));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        ValidateAmounts(debit, credit);

        return new JournalLine(journalEntryId,accountId,costCenterId,projectId,taxRateId,description,debit,credit);
    }

    public void Update(int accountId,int? costCenterId,int? projectId,int? taxRateId,string description,decimal debit,decimal credit)
    {
        Guard.AgainstInvalidId(
            accountId, nameof(accountId));

        ValidateOptionalId(costCenterId, nameof(costCenterId));
        ValidateOptionalId(projectId, nameof(projectId));
        ValidateOptionalId(taxRateId, nameof(taxRateId));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        ValidateAmounts(debit, credit);

        AccountId = accountId;
        CostCenterId = costCenterId;
        ProjectId = projectId;
        TaxRateId = taxRateId;
        Description = description;
        Debit = debit;
        Credit = credit;
    }

    private static void ValidateOptionalId(int? id,string parameterName)
    {
        if (id.HasValue)
            Guard.AgainstInvalidId(id.Value, parameterName);
    }

    private static void ValidateAmounts(decimal debit,decimal credit)
    {
        Guard.AgainstNegativeNumber(debit, nameof(Debit));
        Guard.AgainstNegativeNumber(credit, nameof(Credit));

        if ((debit > 0 && credit > 0) ||
            (debit == 0 && credit == 0))
        {
            throw new ArgumentException(
                "A journal line must have either a debit or a credit amount, not both.");
        }
    }
}

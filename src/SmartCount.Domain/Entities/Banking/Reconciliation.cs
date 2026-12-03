
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Banking;

public class Reconciliation : AuditableEntity
{
    public int BankStatementLineId { get; private set; }
    public int JournalLineId { get; private set; }

    public DateTime ReconciliationDate { get; private set; }

    // Navigation Properties
    public BankStatementLine BankStatementLine { get; private set; } = null!;
    public JournalLine JournalLine { get; private set; } = null!;

    private Reconciliation() { }

    private Reconciliation(int bankStatementLineId,int journalLineId,DateTime reconciliationDate)
    {
        BankStatementLineId = bankStatementLineId;
        JournalLineId = journalLineId;
        ReconciliationDate = reconciliationDate;
    }

    public static Reconciliation Create(int bankStatementLineId,int journalLineId,DateTime reconciliationDate)
    {
        Guard.AgainstInvalidId(
            bankStatementLineId,
            nameof(bankStatementLineId));

        Guard.AgainstInvalidId(
            journalLineId,
            nameof(journalLineId));

        Guard.AgainstDefaultDate(
            reconciliationDate,
            nameof(reconciliationDate));

        return new Reconciliation(bankStatementLineId,journalLineId,reconciliationDate.Date);
    }
}

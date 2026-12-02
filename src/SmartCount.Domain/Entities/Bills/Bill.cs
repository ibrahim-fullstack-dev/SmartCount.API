
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Suppliers;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Bills;

public class Bill : AuditableEntity
{
    public int AccountingPeriodId { get; private set; }
    public int SupplierId { get; private set; }

    public string BillNumber { get; private set; } = null!;

    public DateTime IssueDate { get; private set; }
    public DateTime DueDate { get; private set; }

    public DocumentStatus Status { get; private set; }

    // Navigation Properties
    public AccountingPeriod AccountingPeriod { get; private set; } = null!;
    public Supplier Supplier { get; private set; } = null!;

    public ICollection<BillLine> BillLines { get; private set; }
        = new List<BillLine>();

    private Bill() { }

    private Bill(int accountingPeriodId,int supplierId,string billNumber,DateTime issueDate,DateTime dueDate)
    {
        AccountingPeriodId = accountingPeriodId;
        SupplierId = supplierId;
        BillNumber = billNumber;
        IssueDate = issueDate;
        DueDate = dueDate;
        Status = DocumentStatus.Draft;
    }

    public static Bill Create(int accountingPeriodId,int supplierId,string billNumber,DateTime issueDate,DateTime dueDate)
    {
        Guard.AgainstInvalidId(
            accountingPeriodId,
            nameof(accountingPeriodId));

        Guard.AgainstInvalidId(
            supplierId,
            nameof(supplierId));

        billNumber = Guard.ValidateRequiredText(
            billNumber, 36, nameof(BillNumber));

        Guard.AgainstInvalidDateRange(
            issueDate,
            dueDate,
            nameof(IssueDate),
            nameof(DueDate));

        return new Bill(accountingPeriodId,supplierId,billNumber,issueDate.Date,dueDate.Date);
    }

    public void UpdateDetails(string billNumber,DateTime issueDate,DateTime dueDate)
    {
        EnsureDraft();

        billNumber = Guard.ValidateRequiredText(
            billNumber, 36, nameof(BillNumber));

        Guard.AgainstInvalidDateRange(
            issueDate,
            dueDate,
            nameof(IssueDate),
            nameof(DueDate));

        BillNumber = billNumber;
        IssueDate = issueDate.Date;
        DueDate = dueDate.Date;
    }

    public void Issue()
    {
        EnsureDraft();

        Status = DocumentStatus.Issued;
    }

    public void MarkPartiallyPaid()
    {
        if (Status != DocumentStatus.Issued)
            throw new InvalidOperationException(
                "Only issued bills can be marked as partially paid.");

        Status = DocumentStatus.PartiallyPaid;
    }

    public void MarkPaid()
    {
        if (Status != DocumentStatus.Issued &&
            Status != DocumentStatus.PartiallyPaid)
        {
            throw new InvalidOperationException(
                "Only issued or partially paid bills can be marked as paid.");
        }

        Status = DocumentStatus.Paid;
    }

    public void CancelDraft()
    {
        EnsureDraft();

        Status = DocumentStatus.Cancelled;
    }

    private void EnsureDraft()
    {
        if (Status != DocumentStatus.Draft)
            throw new InvalidOperationException(
                "Only draft bills can be modified.");
    }
}

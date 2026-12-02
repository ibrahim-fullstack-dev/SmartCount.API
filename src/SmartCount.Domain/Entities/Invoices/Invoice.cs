
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Clients;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Invoices;

public class Invoice : AuditableEntity
{
    public int AccountingPeriodId { get; private set; }

    public int ClientId { get; private set; }

    public string InvoiceNumber { get; private set; } = null!;

    public DateTime IssueDate { get; private set; }

    public DateTime DueDate { get; private set; }

    public DocumentStatus Status { get; private set; }

    public AccountingPeriod AccountingPeriod { get; private set; } = null!;

    public Client Client { get; private set; } = null!;

    public ICollection<InvoiceLine> InvoiceLines { get; private set; } = new List<InvoiceLine>();

    private Invoice()
    {
    }

    private Invoice(int accountingPeriodId,int clientId,string invoiceNumber,DateTime issueDate,DateTime dueDate)
    {
        AccountingPeriodId = accountingPeriodId;
        ClientId = clientId;
        InvoiceNumber = invoiceNumber;
        IssueDate = issueDate.Date;
        DueDate = dueDate.Date;
        Status = DocumentStatus.Draft;
    }

    public static Invoice Create(int accountingPeriodId,int clientId,string invoiceNumber,DateTime issueDate,DateTime dueDate)
    {
        Guard.AgainstInvalidId(
            accountingPeriodId,
            nameof(accountingPeriodId));

        Guard.AgainstInvalidId(
            clientId,
            nameof(clientId));

        invoiceNumber = ValidateRequiredText(
            invoiceNumber,
            nameof(InvoiceNumber),
            36);

        Guard.AgainstInvalidDateRange(
            issueDate,
            dueDate,
            nameof(IssueDate),
            nameof(DueDate));

        return new Invoice(accountingPeriodId,clientId,invoiceNumber,issueDate,dueDate);
    }

    public void UpdateDetails(string invoiceNumber,DateTime issueDate,DateTime dueDate)
    {
        EnsureDraft();

        invoiceNumber = ValidateRequiredText(
            invoiceNumber,
            nameof(InvoiceNumber),
            36);

        Guard.AgainstInvalidDateRange(
            issueDate,
            dueDate,
            nameof(IssueDate),
            nameof(DueDate));

        InvoiceNumber = invoiceNumber;
        IssueDate = issueDate.Date;
        DueDate = dueDate.Date;
    }

    public void Issue()
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft invoices can be issued.");
        }

        Status = DocumentStatus.Issued;
    }

    public void MarkPartiallyPaid()
    {
        if (Status != DocumentStatus.Issued)
        {
            throw new InvalidOperationException(
                "Only issued invoices can be partially paid.");
        }

        Status = DocumentStatus.PartiallyPaid;
    }

    public void MarkPaid()
    {
        if (Status != DocumentStatus.Issued &&
            Status != DocumentStatus.PartiallyPaid)
        {
            throw new InvalidOperationException(
                "Only issued or partially paid invoices can be marked as paid.");
        }

        Status = DocumentStatus.Paid;
    }

    public void Cancel()
    {
        if (Status == DocumentStatus.Paid ||
            Status == DocumentStatus.Cancelled)
        {
            throw new InvalidOperationException(
                "This invoice cannot be cancelled.");
        }

        Status = DocumentStatus.Cancelled;
    }

    private void EnsureDraft()
    {
        if (Status != DocumentStatus.Draft)
        {
            throw new InvalidOperationException(
                "Only draft invoices can be modified.");
        }
    }

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }
}

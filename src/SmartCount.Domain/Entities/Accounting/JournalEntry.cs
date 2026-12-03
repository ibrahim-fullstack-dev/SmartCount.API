
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Enums;

namespace SmartCount.Domain.Entities.Accounting;

public class JournalEntry : AuditableEntity
{
    public int AccountingPeriodId { get; private set; }
    public int JournalId { get; private set; }

    public DateTime EntryDate { get; private set; }
    public DateTime? PostingDate { get; private set; }

    public string? ReferenceNumber { get; private set; }
    public string Description { get; private set; } = null!;

    public JournalEntryStatus Status { get; private set; }

    public AccountingPeriod AccountingPeriod { get; private set; } = null!;
    public Journal Journal { get; private set; } = null!;

    public ICollection<JournalLine> JournalLines { get; private set; }
        = new List<JournalLine>();

    private JournalEntry() { }

    private JournalEntry(int accountingPeriodId,int journalId,int userId,DateTime entryDate,string? referenceNumber,string description)
    {
        AccountingPeriodId = accountingPeriodId;
        JournalId = journalId;
        EntryDate = entryDate.Date;
        ReferenceNumber = referenceNumber;
        Description = description;
        Status = JournalEntryStatus.Draft;
    }

    public static JournalEntry Create(int accountingPeriodId,int journalId,int userId,DateTime entryDate,string? referenceNumber,string description)
    {
        Guard.AgainstInvalidId(
            accountingPeriodId, nameof(accountingPeriodId));

        Guard.AgainstInvalidId(
            journalId, nameof(journalId));

        Guard.AgainstInvalidId(
            userId, nameof(userId));

        Guard.AgainstDefaultDate(
            entryDate, nameof(entryDate));

        referenceNumber = Guard.ValidateOptionalText(
            referenceNumber, 36, nameof(ReferenceNumber));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        return new JournalEntry(
            accountingPeriodId,
            journalId,
            userId,
            entryDate,
            referenceNumber,
            description);
    }

    public void UpdateDetails(DateTime entryDate,string? referenceNumber,string description)
    {
        EnsureDraft();

        Guard.AgainstDefaultDate(
            entryDate, nameof(entryDate));

        referenceNumber = Guard.ValidateOptionalText(
            referenceNumber, 36, nameof(ReferenceNumber));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        EntryDate = entryDate.Date;
        ReferenceNumber = referenceNumber;
        Description = description;
    }

    public void Post(DateTime postingDate)
    {
        EnsureDraft();

        Guard.AgainstDefaultDate(
            postingDate, nameof(postingDate));

        PostingDate = postingDate.Date;
        Status = JournalEntryStatus.Posted;
    }

    public void MarkReversed()
    {
        if (Status != JournalEntryStatus.Posted)
            throw new InvalidOperationException(
                "Only posted journal entries can be reversed.");

        Status = JournalEntryStatus.Reversed;
    }

    private void EnsureDraft()
    {
        if (Status != JournalEntryStatus.Draft)
            throw new InvalidOperationException(
                "Only draft journal entries can be modified.");
    }
}

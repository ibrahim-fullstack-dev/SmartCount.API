
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Assets;

public class Depreciation : AuditableEntity
{
    public int FixedAssetId { get; private set; }
    public int JournalEntryId { get; private set; }

    public DateTime DepreciationDate { get; private set; }
    public decimal Amount { get; private set; }

    public FixedAsset FixedAsset { get; private set; } = null!;
    public JournalEntry JournalEntry { get; private set; } = null!;

    private Depreciation() { }

    private Depreciation(int fixedAssetId,int journalEntryId,DateTime depreciationDate,decimal amount)
    {
        FixedAssetId = fixedAssetId;
        JournalEntryId = journalEntryId;
        DepreciationDate = depreciationDate.Date;
        Amount = amount;
    }

    public static Depreciation Create(int fixedAssetId,int journalEntryId,DateTime depreciationDate,decimal amount)
    {
        Guard.AgainstInvalidId(
            fixedAssetId, nameof(fixedAssetId));

        Guard.AgainstInvalidId(
            journalEntryId, nameof(journalEntryId));

        Guard.AgainstDefaultDate(
            depreciationDate, nameof(depreciationDate));

        Guard.AgainstPositiveNumber(
            amount, nameof(amount));

        return new Depreciation(fixedAssetId, journalEntryId, depreciationDate, amount);
    }
}

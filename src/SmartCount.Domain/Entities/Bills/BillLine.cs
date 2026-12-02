
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Bills;

namespace SmartCount.Domain.Entities.Bills;

public class BillLine : AuditableEntity
{
    public int BillId { get; private set; }
    public int AccountId { get; private set; }
    public int? TaxRateId { get; private set; }

    public string Description { get; private set; } = null!;

    public decimal Quantity { get; private set; }
    public decimal UnitPrice { get; private set; }

    public decimal Amount { get; private set; }
    public decimal TaxRatePercent { get; private set; }
    public decimal TaxAmount { get; private set; }

    // Navigation Properties
    public Bill Bill { get; private set; } = null!;
    public Account Account { get; private set; } = null!;

    private BillLine() { }

    private BillLine(int billId,int accountId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        BillId = billId;
        AccountId = accountId;
        TaxRateId = taxRateId;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRatePercent = taxRatePercent;

        CalculateAmounts();
    }

    public static BillLine Create(int billId,int accountId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        Guard.AgainstInvalidId(billId, nameof(billId));
        Guard.AgainstInvalidId(accountId, nameof(accountId));

        if (taxRateId.HasValue)
            Guard.AgainstInvalidId(taxRateId.Value, nameof(taxRateId));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        Guard.AgainstPositiveNumber(quantity, nameof(quantity));
        Guard.AgainstNegativeNumber(unitPrice, nameof(unitPrice));

        Guard.AgainstOutOfRange(
            taxRatePercent, 0m, 100m, nameof(taxRatePercent));

        return new BillLine(billId,accountId,taxRateId,description,quantity,unitPrice,taxRatePercent);
    }

    public void UpdateDetails(int accountId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        Guard.AgainstInvalidId(accountId, nameof(accountId));

        if (taxRateId.HasValue)
            Guard.AgainstInvalidId(taxRateId.Value, nameof(taxRateId));

        description = Guard.ValidateRequiredText(
            description, 500, nameof(Description));

        Guard.AgainstPositiveNumber(quantity, nameof(quantity));
        Guard.AgainstNegativeNumber(unitPrice, nameof(unitPrice));

        Guard.AgainstOutOfRange(
            taxRatePercent, 0m, 100m, nameof(taxRatePercent));

        AccountId = accountId;
        TaxRateId = taxRateId;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRatePercent = taxRatePercent;

        CalculateAmounts();
    }

    private void CalculateAmounts()
    {
        Amount = Math.Round(
            Quantity * UnitPrice,
            2,
            MidpointRounding.AwayFromZero);

        TaxAmount = Math.Round(
            Amount * TaxRatePercent / 100m,
            2,
            MidpointRounding.AwayFromZero);
    }
}

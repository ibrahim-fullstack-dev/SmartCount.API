
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Invoices;

public class InvoiceLine : AuditableEntity
{
    public int AccountId { get; private set; }

    public int InvoiceId { get; private set; }

    public int? TaxRateId { get; private set; }

    public string Description { get; private set; } = null!;

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    public decimal Amount { get; private set; }

    public decimal TaxRatePercent { get; private set; }

    public decimal TaxAmount { get; private set; }

    public Invoice Invoice { get; private set; } = null!;

    public Account Account { get; private set; } = null!;

    private InvoiceLine()
    {
    }

    private InvoiceLine(int accountId,int invoiceId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        AccountId = accountId;
        InvoiceId = invoiceId;
        TaxRateId = taxRateId;
        Description = description;
        Quantity = quantity;
        UnitPrice = unitPrice;
        TaxRatePercent = taxRatePercent;

        CalculateAmounts();
    }

    public static InvoiceLine Create(int accountId,int invoiceId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        Guard.AgainstInvalidId(accountId, nameof(accountId));
        Guard.AgainstInvalidId(invoiceId, nameof(invoiceId));

        if (taxRateId.HasValue)
        {
            Guard.AgainstInvalidId(
                taxRateId.Value,
                nameof(taxRateId));
        }

        description = Guard.ValidateRequiredText(description,500,nameof(Description));

        Guard.AgainstPositiveNumber(
            quantity,
            nameof(quantity));

        Guard.AgainstNegativeNumber(
            unitPrice,
            nameof(unitPrice));

        Guard.AgainstOutOfRange(taxRatePercent, 0, 100, nameof(taxRatePercent));

        return new InvoiceLine(accountId,invoiceId,taxRateId,description,quantity,unitPrice,taxRatePercent);
    }

    public void Update(int accountId,int? taxRateId,string description,decimal quantity,decimal unitPrice,decimal taxRatePercent)
    {
        Guard.AgainstInvalidId(accountId, nameof(accountId));

        if (taxRateId.HasValue)
        {
            Guard.AgainstInvalidId(
                taxRateId.Value,
                nameof(taxRateId));
        }

        description = Guard.ValidateRequiredText(description,500,nameof(Description));

        Guard.AgainstPositiveNumber(
            quantity,
            nameof(quantity));

        Guard.AgainstNegativeNumber(
            unitPrice,
            nameof(unitPrice));

        Guard.AgainstOutOfRange(taxRatePercent, 0, 100, nameof(taxRatePercent));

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

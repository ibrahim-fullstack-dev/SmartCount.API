
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Suppliers;

public class SupplierPayment : AuditableEntity
{
    public int AccountingPeriodId { get; private set; }
    public int SupplierId { get; private set; }

    public decimal Amount { get; private set; }
    public DateTime PaymentDate { get; private set; }
    public string? ReferenceNumber { get; private set; }

    // Navigation Properties
    public AccountingPeriod AccountingPeriod { get; private set; } = null!;
    public Supplier Supplier { get; private set; } = null!;
    public Account Account { get; private set; } = null!;

    private SupplierPayment() { }

    private SupplierPayment(int accountingPeriodId,int supplierId,decimal amount,DateTime paymentDate,string? referenceNumber)
    {
        AccountingPeriodId = accountingPeriodId;
        SupplierId = supplierId;
        Amount = amount;
        PaymentDate = paymentDate;
        ReferenceNumber = referenceNumber;
    }

    public static SupplierPayment Create(int accountingPeriodId,int supplierId,decimal amount,DateTime paymentDate,string? referenceNumber)
    {
        Guard.AgainstInvalidId(
            accountingPeriodId,
            nameof(accountingPeriodId));

        Guard.AgainstInvalidId(
            supplierId,
            nameof(supplierId));

        Guard.AgainstPositiveNumber(
            amount,
            nameof(amount));

        Guard.AgainstDefaultDate(
            paymentDate,
            nameof(paymentDate));

        referenceNumber = Guard.ValidateOptionalText(
            referenceNumber,
            36,
            nameof(ReferenceNumber));

        return new SupplierPayment(accountingPeriodId,supplierId,amount,paymentDate.Date,referenceNumber);
    }
}


using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Banking;

public class BankStatementLine : AuditableEntity
{
    public int BankStatementId { get; private set; }

    public decimal Amount { get; private set; }

    public string? Description { get; private set; }
    public string? ReferenceNumber { get; private set; }

    public DateTime TransactionDate { get; private set; }
    public DateTime ValueDate { get; private set; }

    public BankStatement BankStatement { get; private set; } = null!;

    private BankStatementLine() { }

    private BankStatementLine(int bankStatementId,decimal amount,string? description,string? referenceNumber,DateTime transactionDate,DateTime valueDate)
    {
        BankStatementId = bankStatementId;
        Amount = amount;
        Description = description;
        ReferenceNumber = referenceNumber;
        TransactionDate = transactionDate;
        ValueDate = valueDate;
    }

    public static BankStatementLine Create(int bankStatementId,decimal amount,string? description,string? referenceNumber,DateTime transactionDate,DateTime valueDate)
    {
        Guard.AgainstInvalidId(bankStatementId, nameof(bankStatementId));

        Guard.AgainstZero(amount, nameof(amount));

        description = ValidateOptionalText(
            description, nameof(Description), 500);

        referenceNumber = ValidateOptionalText(
            referenceNumber, nameof(ReferenceNumber), 36);

        ValidateDates(transactionDate, valueDate);

        return new BankStatementLine(bankStatementId,amount,description,referenceNumber,transactionDate,valueDate);
    }

    public void Update(decimal amount,string? description,string? referenceNumber,DateTime transactionDate,DateTime valueDate)
    {
        Guard.AgainstZero(amount, nameof(amount));

        description = ValidateOptionalText(
            description, nameof(Description), 500);

        referenceNumber = ValidateOptionalText(
            referenceNumber, nameof(ReferenceNumber), 36);

        ValidateDates(transactionDate, valueDate);

        Amount = amount;
        Description = description;
        ReferenceNumber = referenceNumber;
        TransactionDate = transactionDate;
        ValueDate = valueDate;
    }

    private static string? ValidateOptionalText(string? value,string propertyName,int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static void ValidateDates(DateTime transactionDate,DateTime valueDate)
    {
        Guard.AgainstDefaultDate(
            transactionDate, nameof(TransactionDate));

        Guard.AgainstDefaultDate(
            valueDate, nameof(ValueDate));
    }
}

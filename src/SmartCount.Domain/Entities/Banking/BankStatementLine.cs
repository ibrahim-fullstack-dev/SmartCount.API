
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

        description = Guard.ValidateOptionalText(
            description, 500, nameof(Description));

        referenceNumber = Guard.ValidateOptionalText(
            referenceNumber,36, nameof(ReferenceNumber));

        Guard.AgainstDefaultDate(transactionDate, nameof(transactionDate));
        Guard.AgainstDefaultDate(valueDate, nameof(valueDate));

        return new BankStatementLine(bankStatementId, amount, description, referenceNumber, transactionDate, valueDate);
    }

    public void Update(decimal amount,string? description,string? referenceNumber,DateTime transactionDate,DateTime valueDate)
    {
        Guard.AgainstZero(amount, nameof(amount));

        description = Guard.ValidateOptionalText(
            description, 500, nameof(Description));

        referenceNumber = Guard.ValidateOptionalText(
            referenceNumber, 36, nameof(ReferenceNumber));

        Guard.AgainstDefaultDate(transactionDate, nameof(transactionDate));
        Guard.AgainstDefaultDate(valueDate, nameof(valueDate));

        Amount = amount;
        Description = description;
        ReferenceNumber = referenceNumber;
        TransactionDate = transactionDate;
        ValueDate = valueDate;
    }

}

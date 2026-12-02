
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;

namespace SmartCount.Domain.Entities.Clients;

public class ClientPayment : AuditableEntity
{
    public int AccountingPeriodId { get; private set; }

    public int ClientId { get; private set; }

    public DateTime PaymentDate { get; private set; }

    public decimal Amount { get; private set; }

    public string? ReferenceNumber { get; private set; }

    public AccountingPeriod AccountingPeriod { get; private set; } = null!;

    public Client Client { get; private set; } = null!;

    private ClientPayment()
    {
    }

    private ClientPayment(int accountingPeriodId,int clientId,DateTime paymentDate,decimal amount,string? referenceNumber)
    {
        AccountingPeriodId = accountingPeriodId;
        ClientId = clientId;
        PaymentDate = paymentDate.Date;
        Amount = amount;
        ReferenceNumber = referenceNumber;
    }

    public static ClientPayment Create(int accountingPeriodId,int clientId,DateTime paymentDate,decimal amount,string? referenceNumber)
    {
        Guard.AgainstInvalidId(
            accountingPeriodId,
            nameof(accountingPeriodId));

        Guard.AgainstInvalidId(
            clientId,
            nameof(clientId));

        Guard.AgainstDefaultDate(
            paymentDate,
            nameof(paymentDate));

        Guard.AgainstPositiveNumber(
            amount,
            nameof(amount));

        referenceNumber = ValidateOptionalText(
            referenceNumber,
            nameof(ReferenceNumber),
            36);

        return new ClientPayment(accountingPeriodId,clientId,paymentDate,amount,referenceNumber);
    }

    public void Update(DateTime paymentDate,decimal amount,string? referenceNumber)
    {
        Guard.AgainstDefaultDate(
            paymentDate,
            nameof(paymentDate));

        Guard.AgainstPositiveNumber(
            amount,
            nameof(amount));

        referenceNumber = ValidateOptionalText(
            referenceNumber,
            nameof(ReferenceNumber),
            36);

        PaymentDate = paymentDate.Date;
        Amount = amount;
        ReferenceNumber = referenceNumber;
    }

    private static string? ValidateOptionalText(string? value,string propertyName,int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }
}

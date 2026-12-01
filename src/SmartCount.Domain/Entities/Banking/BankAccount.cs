
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Accounting;
using SmartCount.Domain.Entities.Organization;
using SmartCount.Domain.Entities.System;

namespace SmartCount.Domain.Entities.Banking;

public class BankAccount : AuditableEntity
{
    public int AccountId { get; private set; }
    public int CompanyId { get; private set; }
    public int CurrencyId { get; private set; }

    public string AccountNumber { get; private set; } = null!;
    public string BankName { get; private set; } = null!;
    public string? RoutingNumber { get; private set; }

    // Navigation Properties
    public Account Account { get; private set; } = null!;
    public Company Company { get; private set; } = null!;
    public Currency Currency { get; private set; } = null!;

    private BankAccount() { }

    private BankAccount(int accountId,int companyId,int currencyId,string accountNumber,string bankName,string? routingNumber)
    {
        AccountId = accountId;
        CompanyId = companyId;
        CurrencyId = currencyId;
        AccountNumber = accountNumber;
        BankName = bankName;
        RoutingNumber = routingNumber;
    }

    public static BankAccount Create(int accountId,int companyId,int currencyId,string accountNumber,string bankName,string? routingNumber)
    {
        Guard.AgainstInvalidId(accountId, nameof(accountId));
        Guard.AgainstInvalidId(companyId, nameof(companyId));
        Guard.AgainstInvalidId(currencyId, nameof(currencyId));

        accountNumber = ValidateRequiredText(
            accountNumber, nameof(AccountNumber), 36);

        bankName = ValidateRequiredText(
            bankName, nameof(BankName), 80);

        routingNumber = ValidateOptionalText(
            routingNumber, nameof(RoutingNumber), 36);

        return new BankAccount(accountId,companyId,currencyId,accountNumber,bankName,routingNumber);
    }

    public void UpdateDetails(string accountNumber,string bankName,string routingNumber)
    {
        AccountNumber = ValidateRequiredText(
            accountNumber, nameof(AccountNumber), 36);

        BankName = ValidateRequiredText(
            bankName, nameof(BankName), 80);

        RoutingNumber = ValidateRequiredText(
            routingNumber, nameof(RoutingNumber), 36);
    }

    public void ChangeCurrency(int currencyId)
    {
        Guard.AgainstInvalidId(currencyId, nameof(currencyId));

        CurrencyId = currencyId;
    }

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string? ValidateOptionalText(string? value, string propertyName, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }
}

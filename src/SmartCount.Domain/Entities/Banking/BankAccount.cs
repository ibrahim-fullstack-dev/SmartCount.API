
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

        accountNumber = Guard.ValidateRequiredText(accountNumber, 36, nameof(AccountNumber));

        bankName = Guard.ValidateRequiredText(bankName, 80, nameof(BankName));

        routingNumber = Guard.ValidateOptionalText(routingNumber, 36, nameof(RoutingNumber));

        return new BankAccount(accountId,companyId,currencyId,accountNumber,bankName,routingNumber);
    }

    public void UpdateDetails(string accountNumber,string bankName,string routingNumber)
    {
        AccountNumber = Guard.ValidateRequiredText(accountNumber, 36, nameof(AccountNumber));

        BankName = Guard.ValidateRequiredText(bankName, 80, nameof(BankName));

        RoutingNumber = Guard.ValidateOptionalText(routingNumber, 36, nameof(RoutingNumber));
    }

    public void ChangeCurrency(int currencyId)
    {
        Guard.AgainstInvalidId(currencyId, nameof(currencyId));

        CurrencyId = currencyId;
    }

}

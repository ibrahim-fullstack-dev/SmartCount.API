
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.Tenancy;

public class Plan: BaseEntity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }

    public decimal MonthlyPrice { get; private set; }
    public decimal YearlyPrice { get; private set; }

    public int CurrencyId { get; private set; }

    public bool IsActive { get; private set; }

    private Plan() { }

    private Plan(string code,string name,string? description,decimal monthlyPrice,decimal yearlyPrice,int currencyId)
    {
        Code = code;
        Name = name;
        Description = description;
        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
        CurrencyId = currencyId;
        IsActive = true;
    }

    public static Plan Create(string code,string name,decimal monthlyPrice,decimal yearlyPrice,int currencyId,string? description = null)
    {
        code = Guard.ValidateCode(code, 9, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        description = Guard.ValidateOptionalText(description, 500, nameof(Description));

        ValidatePrice(monthlyPrice, nameof(monthlyPrice));
        ValidatePrice(yearlyPrice, nameof(yearlyPrice));

        Guard.AgainstInvalidId(currencyId, nameof(CurrencyId));

        return new Plan(code,name,description,monthlyPrice,yearlyPrice,currencyId);
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        Description = Guard.ValidateOptionalText(description, 500, nameof(Description));
    }

    public void UpdatePricing(decimal monthlyPrice, decimal yearlyPrice)
    {
        ValidatePrice(monthlyPrice, nameof(monthlyPrice));
        ValidatePrice(yearlyPrice, nameof(yearlyPrice));

        MonthlyPrice = monthlyPrice;
        YearlyPrice = yearlyPrice;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static void ValidatePrice(decimal price, string propertyName)
    {
        Guard.AgainstPositiveNumber(price, propertyName);

        if (price != decimal.Round(price, 2))
            throw new ArgumentException(
                "Price cannot have more than 2 decimal places.",
                propertyName);
    }
}

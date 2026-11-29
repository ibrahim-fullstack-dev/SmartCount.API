
using SmartCount.Domain.Common;

namespace SmartCount.Domain.Entities.Tenancy;

public class Plan
{
    public int Id { get; private set; }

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
        code = ValidateCode(code);
        name = ValidateRequiredText(name, nameof(Name), 120);
        description = ValidateOptionalText(description, nameof(Description), 500);

        ValidatePrice(monthlyPrice, nameof(monthlyPrice));
        ValidatePrice(yearlyPrice, nameof(yearlyPrice));

        Guard.AgainstInvalidId(currencyId, nameof(CurrencyId));

        return new Plan(code,name,description,monthlyPrice,yearlyPrice,currencyId);
    }

    public void UpdateDetails(string name, string? description)
    {
        Name = ValidateRequiredText(name, nameof(Name), 120);
        Description = ValidateOptionalText(description, nameof(Description), 500);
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

    private static string ValidateCode(string code)
    {
        Guard.AgainstNullOrWhiteSpace(code, nameof(Code));

        code = code.Trim().ToUpperInvariant();

        Guard.AgainstMaxLength(code, 36, nameof(Code));

        if (code.Any(c =>!((c >= 'A' && c <= 'Z') ||(c >= '0' && c <= '9') ||c == '_')))
        {
            throw new ArgumentException(
                "Plan code contains invalid characters.",
                nameof(Code));
        }

        return code;
    }

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string? ValidateOptionalText(string? value,string propertyName,int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static void ValidatePrice(decimal price, string propertyName)
    {
        if (price < 0)
            throw new ArgumentOutOfRangeException(
                propertyName, "Price cannot be negative.");

        if (price != decimal.Round(price, 2))
            throw new ArgumentException(
                "Price cannot have more than 2 decimal places.",
                propertyName);
    }
}

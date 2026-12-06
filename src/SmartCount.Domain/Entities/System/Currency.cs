using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.System;

public class Currency: AuditableEntity
{
    public string Code { get; private set; } = null!;
    public string NameAr { get; private set; } = null!;
    public string NameEn { get; private set; } = null!;
    public string? Symbol { get; private set; }
    public byte DecimalPlaces { get; private set; }
    public bool IsActive { get; private set; }

    public bool IsSystem { get; private set; }

    private Currency() { }

    private Currency(string code,string nameAr,string nameEn,string? symbol,byte decimalPlaces)
    {
        Code = code;
        NameAr = nameAr;
        NameEn = nameEn;
        Symbol = symbol;
        DecimalPlaces = decimalPlaces;
        IsActive = true;
    }

    public static Currency Create(string code,string nameAr,string nameEn,string? symbol = null,byte decimalPlaces = 2)
    {
        code = ValidateCurrencyCode(code);
        nameAr = ValidateRequiredText(nameAr, nameof(NameAr), 120);
        nameEn = ValidateRequiredText(nameEn, nameof(NameEn), 120);
        symbol = ValidateSymbol(symbol);

        if (decimalPlaces > 4)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

        return new Currency(code, nameAr, nameEn, symbol, decimalPlaces);
    }

    public void UpdateDetails(string nameAr,string nameEn,string? symbol)
    {
        nameAr = ValidateRequiredText(nameAr, nameof(NameAr), 120);
        nameEn = ValidateRequiredText(nameEn, nameof(NameEn), 120);
        symbol = ValidateSymbol(symbol);

        NameAr = nameAr;
        NameEn = nameEn;
        Symbol = symbol;
    }

    public void ChangeDecimalPlaces(byte decimalPlaces)
    {
        if (decimalPlaces > 4)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

        DecimalPlaces = decimalPlaces;
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string ValidateCurrencyCode(string code)
    {
        code = Guard.ValidateRequiredText(
            code, 3, nameof(Code));

        code = code.ToUpperInvariant();

        if (code.Length != 3 || !code.All(c => c is >= 'A' and <= 'Z'))
            throw new ArgumentException(
                "Currency code must contain exactly three English letters.",
                nameof(Code));

        return code;
    }

    private static string? ValidateSymbol(string? symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
            return null;

        symbol = symbol.Trim();

        Guard.AgainstMaxLength(symbol, 10, nameof(Symbol));

        return symbol;
    }
}
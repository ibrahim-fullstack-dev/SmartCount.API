
using SmartCount.Domain.Common;

namespace SmartCount.Domain.Entities.System;

public class Feature
{
    public int Id { get; private set; }

    public string Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    private Feature() { }

    private Feature(string code, string name, string? description)
    {
        Code = code;
        Name = name;
        Description = description;
        IsActive = true;
    }

    public static Feature Create(string code,string name,string? description = null)
    {
        code = ValidateCode(code);
        name = ValidateRequiredText(name, nameof(Name), 120);
        description = ValidateOptionalText(description, nameof(Description), 500);

        return new Feature(code, name, description);
    }

    public void UpdateDetails(string name,string code, string? description)
    {
        Code = ValidateCode(code);
        Name = ValidateRequiredText(name, nameof(Name), 120);
        Description = ValidateOptionalText(description, nameof(Description), 500);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private static string ValidateCode(string code)
    {
        Guard.AgainstNullOrWhiteSpace(code, nameof(Code));

        code = code.Trim().ToUpperInvariant();

        Guard.AgainstMaxLength(code, 50, nameof(Code));

        if (code.Any(c => !((c >= 'A' && c <= 'Z') || (c >= '0' && c <= '9') || c == '_')))
        {
            throw new ArgumentException(
                "Feature code contains invalid characters.",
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
}

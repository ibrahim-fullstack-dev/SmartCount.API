
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

namespace SmartCount.Domain.Entities.System;

public class Feature: BaseEntity
{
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
        code = Guard.ValidateCode(code, 9, nameof(Code));
        name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        description = Guard.ValidateOptionalText(description, 500, nameof(Description));

        return new Feature(code, name, description);
    }

    public void UpdateDetails(string name,string code, string? description)
    {
        Code = ValidateCode(code);
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        Description = Guard.ValidateOptionalText(description, 500, nameof(Description));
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

}

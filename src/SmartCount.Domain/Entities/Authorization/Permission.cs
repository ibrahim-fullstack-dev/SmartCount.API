using SmartCount.Domain.Common;

namespace SmartCount.Domain.Entities.Authorization;

public class Permission
{
    public int Id { get; private set; }

    public string Code { get; private set; } = null!;

    public string Name { get; private set; } = null!;

    public string? Description { get; private set; }

    public bool IsActive { get; private set; }

    private Permission() { }

    private Permission(string code,string name,string? description)
    {
        Code = Guard.ValidateCode(code, 100, nameof(Code), true);
        Name = Guard.ValidateRequiredText(name, 150, nameof(Name));
        Description = Guard.ValidateOptionalText(description, 500, nameof(Description));

        IsActive = true;
    }

    public static Permission Create(string code,string name,string? description = null)
    {
        return new Permission(code, name, description);
    }

    public void Update(string name,string? description)
    {
        Name = Guard.ValidateRequiredText(name, 150, nameof(Name));
        Description = Guard.ValidateOptionalText(description, 500, nameof(Description));
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

}
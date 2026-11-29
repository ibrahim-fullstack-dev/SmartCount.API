using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Common;

namespace SmartCount.Domain.Entities.Tenancy;

public class Tenant : AuditableEntity
{
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string Domain { get; private set; } = null!;

    public bool IsActive { get; private set; }
    public bool IsSuspended { get; private set; }

    private Tenant() { }

    private Tenant(string code, string name, string domain)
    {
        Code = ValidateCode(code);
        Name = ValidateName(name);
        Domain = NormalizeDomain(domain);

        IsActive = true;
        IsSuspended = false;
    }

    public static Tenant Create(string code,string name,string domain)
    {
        return new Tenant(code, name, domain);
    }

    public void UpdateDetails(string name, string domain)
    {
        name = ValidateName(name);
        domain = NormalizeDomain(domain);

        Name = name;
        Domain = domain;
    }

    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException("Tenant is already active.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException("Tenant is already inactive.");

        IsActive = false;
        IsSuspended = false;
    }

    public void Suspend()
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "An inactive tenant cannot be suspended.");

        if (IsSuspended)
            throw new InvalidOperationException(
                "Tenant is already suspended.");

        IsSuspended = true;
    }

    public void Unsuspend()
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "An inactive tenant cannot be unsuspended.");

        if (!IsSuspended)
            throw new InvalidOperationException(
                "Tenant is not suspended.");

        IsSuspended = false;
    }

    private static string ValidateCode(string code)
    {
        return ValidateRequiredText(code, nameof(Code), 36);
    }

    private static string ValidateName(string name)
    {
        return ValidateRequiredText(name, nameof(Name), 120);
    }

    private static string ValidateRequiredText(string value,string propertyName,int maxLength)
    {
        Guard.AgainstNullOrWhiteSpace(value, propertyName);

        value = value.Trim();

        Guard.AgainstMaxLength(value, maxLength, propertyName);

        return value;
    }

    private static string NormalizeDomain(string domain)
    {
        Guard.AgainstNullOrWhiteSpace(domain, nameof(Domain));

        domain = domain.Trim().ToLowerInvariant();

        Guard.AgainstMaxLength(domain, 255, nameof(Domain));

        if (Uri.CheckHostName(domain) != UriHostNameType.Dns)
        {
            throw new ArgumentException(
                "Domain must be a valid DNS hostname.",
                nameof(Domain));
        }

        return domain;
    }
}
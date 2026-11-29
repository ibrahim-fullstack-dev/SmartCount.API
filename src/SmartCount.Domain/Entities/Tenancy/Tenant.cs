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

    private Tenant()
    {
    }

    private Tenant(string code, string name, string domain)
    {
        Guard.AgainstMaxLength(code, 36, nameof(Code));
        Guard.AgainstMaxLength(name, 120, nameof(Name));

        Code = code;
        Name = name;
        Domain = NormalizeDomain(domain);

        IsActive = true;
        IsSuspended = false;
    }

    public static Tenant Create(string code, string name, string domain)
    {
        return new Tenant(code, name, domain);
    }

    public void UpdateDetails(string name, string domain)
    {
        // Validate everything before changing the entity
        Guard.AgainstMaxLength(name, 120, nameof(Name));
        var validatedDomain = NormalizeDomain(domain);

        Name = name;
        Domain = validatedDomain;
    }

    public void Activate()
    {
        if (IsActive)
        {
            throw new InvalidOperationException(
                "Tenant is already active.");
        }

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "Tenant is already inactive.");
        }

        IsActive = false;
        IsSuspended = false;
    }

    public void Suspend()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "An inactive tenant cannot be suspended.");
        }

        if (IsSuspended)
        {
            throw new InvalidOperationException(
                "Tenant is already suspended.");
        }

        IsSuspended = true;
    }

    public void Unsuspend()
    {
        if (!IsActive)
        {
            throw new InvalidOperationException(
                "An inactive tenant cannot be unsuspended.");
        }

        if (!IsSuspended)
        {
            throw new InvalidOperationException(
                "Tenant is not suspended.");
        }

        IsSuspended = false;
    }

    private static string NormalizeDomain(string domain)
    {
        Guard.AgainstMaxLength(domain,255,nameof(Domain));

        string normalized = domain.ToLowerInvariant();

        if (Uri.CheckHostName(normalized) != UriHostNameType.Dns)
        {
            throw new ArgumentException(
                "Domain must be a valid DNS hostname.",
                nameof(Domain));
        }

        return normalized;
    }
}

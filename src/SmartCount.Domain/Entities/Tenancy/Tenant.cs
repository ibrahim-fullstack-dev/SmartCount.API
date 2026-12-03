
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;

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
        Code = Guard.ValidateCode(code, 36, nameof(Code));
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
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
        Name = Guard.ValidateRequiredText(name, 120, nameof(Name));
        Domain = NormalizeDomain(domain);
    }

    public void Activate()
    {
        if (IsActive)
            throw new InvalidOperationException(
                "Tenant is already active.");

        IsActive = true;
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new InvalidOperationException(
                "Tenant is already inactive.");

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

    private static string NormalizeDomain(string domain)
    {
        domain = Guard.ValidateRequiredText(
            domain, 255, nameof(Domain));

        domain = domain.ToLowerInvariant();

        if (Uri.CheckHostName(domain) != UriHostNameType.Dns)
        {
            throw new ArgumentException(
                "Domain must be a valid DNS hostname.",
                nameof(Domain));
        }

        return domain;
    }
}

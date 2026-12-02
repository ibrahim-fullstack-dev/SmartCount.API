
using SmartCount.Domain.Common;
using SmartCount.Domain.Common.Entities;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Domain.Entities.Projects;

public class Project : AuditableEntity
{
    public int CompanyId { get; private set; }

    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }

    public bool IsActive { get; private set; }

    public Company Company { get; private set; } = null!;

    private Project() { }

    private Project(int companyId,string code,string name,DateTime startDate,DateTime endDate)
    {
        CompanyId = companyId;
        Code = code;
        Name = name;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
        IsActive = true;
    }

    public static Project Create(int companyId,string code,string name,DateTime startDate,DateTime endDate)
    {
        Guard.AgainstInvalidId(companyId, nameof(companyId));

        code = Guard.ValidateRequiredText(
            code, 9, nameof(Code));

        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        Guard.AgainstInvalidDateRange(
            startDate,
            endDate,
            nameof(StartDate),
            nameof(EndDate));

        return new Project(
            companyId,
            code,
            name,
            startDate,
            endDate);
    }

    public void UpdateDetails(string name,DateTime startDate,DateTime endDate)
    {
        name = Guard.ValidateRequiredText(
            name, 120, nameof(Name));

        Guard.AgainstInvalidDateRange(
            startDate,
            endDate,
            nameof(StartDate),
            nameof(EndDate));

        Name = name;
        StartDate = startDate.Date;
        EndDate = endDate.Date;
    }

    public void Activate()
    {
        IsActive = true;
    }

    public void Deactivate()
    {
        IsActive = false;
    }
}

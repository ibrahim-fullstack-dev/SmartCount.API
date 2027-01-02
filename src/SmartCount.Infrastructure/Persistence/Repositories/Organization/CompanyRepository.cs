using SmartCount.Application.Features.Companies.Interfaces;
using SmartCount.Domain.Entities.Organization;

namespace SmartCount.Infrastructure.Persistence.Repositories;

public class CompanyRepository : GenericRepository<Company>, ICompanyRepository
{
    public CompanyRepository(SmartCountContext context): base(context)
    {
    }
}
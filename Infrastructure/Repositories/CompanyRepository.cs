using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class CompanyRepository : Repository<Company>, ICompanyRepository
{
    public CompanyRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
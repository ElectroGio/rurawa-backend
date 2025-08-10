using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class RoleRepository : Repository<Role>, IRoleRepository
{
    public RoleRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }
}
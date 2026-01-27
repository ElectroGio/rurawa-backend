using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public sealed class GroupRepository : Repository<Group>, IGroupRepository
{
    public GroupRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IEnumerable<Group>> GetGroupsByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Group>()
            .Where(g => g.CompanyId == companyId)
            .Include(g=> g.Users)
            .ToListAsync(cancellationToken);
    }

    public async Task<Group?> GetGroupWithUsersAsync(Guid groupId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Set<Group>()
            .Include(g => g.Users)
            .FirstOrDefaultAsync(g => g.Id == groupId, cancellationToken);
    }
}

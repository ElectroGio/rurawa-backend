using Domain.Entities;

namespace Domain.Abstractions;

public interface IGroupRepository : IRepository<Group>
{
    Task<IEnumerable<Group>> GetGroupsByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<Group?> GetGroupWithUsersAsync(Guid groupId, CancellationToken cancellationToken = default);
}

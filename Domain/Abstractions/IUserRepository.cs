using Domain.Entities;

namespace Domain.Abstractions;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetUserWithRolesAsync(Guid userId, CancellationToken cancellationToken = default);
}
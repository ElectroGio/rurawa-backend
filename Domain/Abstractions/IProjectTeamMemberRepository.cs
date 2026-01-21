using Domain.Entities;

namespace Domain.Abstractions;

public interface IProjectTeamMemberRepository
{
    Task<ProjectTeamMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<ProjectTeamMember>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<List<ProjectTeamMember>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ProjectTeamMember?> GetByProjectUserRoleAsync(Guid projectId, Guid userId, string role, CancellationToken cancellationToken = default);
    void Add(ProjectTeamMember member);
    void Update(ProjectTeamMember member);
    void Delete(ProjectTeamMember member);
}

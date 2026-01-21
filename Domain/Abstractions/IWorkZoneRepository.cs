using Domain.Entities;

namespace Domain.Abstractions;

public interface IWorkZoneRepository
{
    Task<WorkZone?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<WorkZone>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default);
    Task<WorkZone?> GetByNameAndProjectIdAsync(string name, Guid projectId, CancellationToken cancellationToken = default);
    void Add(WorkZone workZone);
    void Update(WorkZone workZone);
    void Delete(WorkZone workZone);
}

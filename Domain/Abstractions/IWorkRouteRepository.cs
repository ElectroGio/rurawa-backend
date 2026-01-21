using Domain.Entities;

namespace Domain.Abstractions;

public interface IWorkRouteRepository
{
    Task<WorkRoute?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<WorkRoute>> GetByActivityIdAsync(Guid activityId, CancellationToken cancellationToken = default);
    Task<List<WorkRoute>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken cancellationToken = default);
    Task<WorkRoute?> GetByActivityAndTechnicianAsync(Guid activityId, Guid technicianId, CancellationToken cancellationToken = default);
    void Add(WorkRoute workRoute);
    void Update(WorkRoute workRoute);
    void Delete(WorkRoute workRoute);
}

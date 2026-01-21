using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class WorkZoneRepository : IWorkZoneRepository
{
    private readonly ApplicationDbContext _context;

    public WorkZoneRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WorkZone?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkZone>()
            .FirstOrDefaultAsync(wz => wz.Id == id, cancellationToken);
    }

    public async Task<List<WorkZone>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkZone>()
            .Where(wz => wz.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task<WorkZone?> GetByNameAndProjectIdAsync(string name, Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkZone>()
            .FirstOrDefaultAsync(wz => wz.Name == name && wz.ProjectId == projectId, cancellationToken);
    }

    public void Add(WorkZone workZone)
    {
        _context.Set<WorkZone>().Add(workZone);
    }

    public void Update(WorkZone workZone)
    {
        _context.Set<WorkZone>().Update(workZone);
    }

    public void Delete(WorkZone workZone)
    {
        _context.Set<WorkZone>().Remove(workZone);
    }
}

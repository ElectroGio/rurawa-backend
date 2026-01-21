using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class WorkRouteRepository : IWorkRouteRepository
{
    private readonly ApplicationDbContext _context;

    public WorkRouteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<WorkRoute?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkRoute>()
            .Include(wr => wr.Technician)
            .Include(wr => wr.Activity)
            .FirstOrDefaultAsync(wr => wr.Id == id, cancellationToken);
    }

    public async Task<List<WorkRoute>> GetByActivityIdAsync(Guid activityId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkRoute>()
            .Include(wr => wr.Technician)
            .Where(wr => wr.ActivityId == activityId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<WorkRoute>> GetByTechnicianIdAsync(Guid technicianId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkRoute>()
            .Include(wr => wr.Activity)
            .Where(wr => wr.TechnicianId == technicianId)
            .ToListAsync(cancellationToken);
    }

    public async Task<WorkRoute?> GetByActivityAndTechnicianAsync(Guid activityId, Guid technicianId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<WorkRoute>()
            .FirstOrDefaultAsync(wr => wr.ActivityId == activityId && wr.TechnicianId == technicianId, cancellationToken);
    }

    public void Add(WorkRoute workRoute)
    {
        _context.Set<WorkRoute>().Add(workRoute);
    }

    public void Update(WorkRoute workRoute)
    {
        _context.Set<WorkRoute>().Update(workRoute);
    }

    public void Delete(WorkRoute workRoute)
    {
        _context.Set<WorkRoute>().Remove(workRoute);
    }
}

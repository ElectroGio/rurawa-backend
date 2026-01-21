using Domain.Abstractions;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProjectTeamMemberRepository : IProjectTeamMemberRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectTeamMemberRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<ProjectTeamMember?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProjectTeamMember>()
            .Include(ptm => ptm.User)
            .FirstOrDefaultAsync(ptm => ptm.Id == id, cancellationToken);
    }

    public async Task<List<ProjectTeamMember>> GetByProjectIdAsync(Guid projectId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProjectTeamMember>()
            .Include(ptm => ptm.User)
            .Where(ptm => ptm.ProjectId == projectId)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ProjectTeamMember>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProjectTeamMember>()
            .Include(ptm => ptm.Project)
            .Where(ptm => ptm.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ProjectTeamMember?> GetByProjectUserRoleAsync(Guid projectId, Guid userId, string role, CancellationToken cancellationToken = default)
    {
        return await _context.Set<ProjectTeamMember>()
            .FirstOrDefaultAsync(ptm => ptm.ProjectId == projectId && ptm.UserId == userId && ptm.Role == role, cancellationToken);
    }

    public void Add(ProjectTeamMember member)
    {
        _context.Set<ProjectTeamMember>().Add(member);
    }

    public void Update(ProjectTeamMember member)
    {
        _context.Set<ProjectTeamMember>().Update(member);
    }

    public void Delete(ProjectTeamMember member)
    {
        _context.Set<ProjectTeamMember>().Remove(member);
    }
}

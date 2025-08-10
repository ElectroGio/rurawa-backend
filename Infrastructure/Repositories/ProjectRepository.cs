using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class ProjectRepository: Repository<Project>, IProjectRepository
{
    public  ProjectRepository(ApplicationDbContext dbContext): base(dbContext)
    {
        
    }
}
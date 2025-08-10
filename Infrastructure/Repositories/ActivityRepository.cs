using Domain.Abstractions;
using Domain.Entities;

namespace Infrastructure.Repositories;

public sealed class ActivityRepository: Repository<Activity>, IActivityRepository
{
    public ActivityRepository(ApplicationDbContext context) : base(context)
    {
    }
}
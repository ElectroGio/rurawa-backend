using System.Linq.Expressions;
using Domain.Abstractions;
using Domain.Entities.Base;
using Domain.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public abstract class Repository<TEntity> : IRepository<TEntity> where TEntity : DomainObject
{
    private readonly ApplicationDbContext _context;
    
    protected ApplicationDbContext DbContext => _context;

    public Repository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<TEntity> GetByIdAsync(Guid id)
    {
        return await _context.Set<TEntity>().FindAsync(id);
    }

    // public async Task<IEnumerable<TEntity>> GetAsync()
    // {
    //     return await _context.Set<TEntity>().ToListAsync();
    // }
    
    public async Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>>? predicate, params Expression<Func<TEntity, object>>[] includes)
    {
        IQueryable<TEntity> query = _context.Set<TEntity>();
        if (includes.Any())
        {
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
        }
        return await query
            .Where(predicate)
            .Where(u => !u.IsDeleted)
            .Where(u => u.IsActive)
            .ToListAsync()
            .ConfigureAwait(false);
    }

    public async Task AddAsync(TEntity entity)
    {
        await _context.Set<TEntity>().AddAsync(entity);
    }

    public Task UpdateAsync(TEntity entity)
    {
        _context.Set<TEntity>().Update(entity);
        return Task.CompletedTask;
    }
    
    public async Task DeleteAsync(Guid id)
    {
        // 1. Try to find a document by id.
        var record = await this.GetByIdAsync(id);
        if (record is null)
            // Nanai cucas mi rey, ese proyecto no existe
            throw new ProjectNotFoundException(id);

        // 2. Change the value of "IsDeleted" property to true.
        _context.Entry(record).Property("IsDeleted").CurrentValue = true;

        // 3. Update the property in DB.
        _context.Set<TEntity>().Update(record);
        // 4. Commit changes in DB.
        await _context.SaveChangesAsync();
    }
}
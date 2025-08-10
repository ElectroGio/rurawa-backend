using System.Linq.Expressions;

namespace Domain.Abstractions;

public interface IRepository<TEntity> where TEntity : class
{
    Task<TEntity> GetByIdAsync(Guid id);
    // Task<IEnumerable<TEntity>> GetAsync();

    Task<IEnumerable<TEntity>> GetAsync(Expression<Func<TEntity, bool>>? predicate,
        params Expression<Func<TEntity, object>>[] includes);

    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(Guid id);
}
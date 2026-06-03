using BpoTestTask.Database.Models.Base;
using BpoTestTask.Database.Repositories;

namespace BpoTestTask.Services.Base;

public abstract class ServiceBase<TEntity>(IRepositoryBase<TEntity> repository)
    : IServiceBase<TEntity>
    where TEntity : ModelBase
{
    public virtual Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return repository.GetByIdAsync(id, cancellationToken);
    }

    public virtual Task<List<TEntity>> GetPageAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default)
    {
        return repository.GetPageAsync(page, size, cancellationToken);
    }

    public virtual Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default)
    {
        return repository.AddAsync(entity, cancellationToken);
    }

    public virtual void Update(TEntity entity)
    {
        repository.Update(entity);
    }

    public virtual void Delete(TEntity entity)
    {
        repository.Delete(entity);
    }

    public Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default)
    {
        return repository.SaveChangesAsync(cancellationToken);
    }
}

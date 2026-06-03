using BpoTestTask.Database.Models.Base;

namespace BpoTestTask.Database.Repositories;

public interface IRepositoryBase<TEntity>
    where TEntity : ModelBase
{
    Task<TEntity?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<TEntity>> GetPageAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default);

    Task<int> CountAsync(
        CancellationToken cancellationToken = default);

    Task AddAsync(
        TEntity entity,
        CancellationToken cancellationToken = default);

    void Update(TEntity entity);

    void Delete(TEntity entity);

    Task<int> SaveChangesAsync(
        CancellationToken cancellationToken = default);
}

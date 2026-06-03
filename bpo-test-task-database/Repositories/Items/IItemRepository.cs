using BpoTestTask.Database.Models;

namespace BpoTestTask.Database.Repositories;

public interface IItemRepository : IRepositoryBase<Item>
{
    Task<Item?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<List<Item>> GetByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasOrderItemsAsync(
        Guid itemId,
        CancellationToken cancellationToken = default);
}
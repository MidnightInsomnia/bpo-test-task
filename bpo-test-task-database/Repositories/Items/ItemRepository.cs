using Microsoft.EntityFrameworkCore;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Common;

namespace BpoTestTask.Database.Repositories;

public class ItemRepository(AppDbContext context) : RepositoryBase<Item>(context), IItemRepository
{
    public override async Task<List<Item>> GetPageAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (size is < 1 or > PaginationDefaults.MaxPageSize)
        {
            size = PaginationDefaults.DefaultPageSize;
        }

        return await Context.Items
            .OrderBy(x => x.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<Item?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return await Context.Items
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<List<Item>> GetByIdsAsync(
        IEnumerable<Guid> ids,
        CancellationToken cancellationToken = default)
    {
        var itemIds = ids
            .Distinct()
            .ToList();

        return await Context.Items
            .Where(x => itemIds.Contains(x.Id))
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await Context.Items
            .AnyAsync(
                x => x.Code == code &&
                     (!excludeId.HasValue || x.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> HasOrderItemsAsync(
        Guid itemId,
        CancellationToken cancellationToken = default)
    {
        return await Context.OrderItems
            .AnyAsync(x => x.ItemId == itemId, cancellationToken);
    }
}

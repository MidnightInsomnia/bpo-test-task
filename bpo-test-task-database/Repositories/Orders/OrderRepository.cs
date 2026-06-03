using Microsoft.EntityFrameworkCore;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Common;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Database.Repositories;

public class OrderRepository(AppDbContext context) : RepositoryBase<Order>(context), IOrderRepository
{
    public async Task<Order?> GetDetailedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await Context.Orders
            .Include(x => x.Customer)
            .Include(x => x.Items)
                .ThenInclude(x => x.Item)
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<List<Order>> GetDetailedPageAsync(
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

        return await Context.Orders
            .Include(x => x.Customer)
            .Include(x => x.Items)
            .ThenInclude(x => x.Item)
            .OrderByDescending(x => x.OrderDate)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Order>> GetByCustomerIdPageAsync(
        Guid customerId,
        OrderStatus? status = null,
        int page = 1,
        int size = 20,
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

        IQueryable<Order> query = Context.Orders
            .Include(x => x.Customer)
            .Include(x => x.Items)
                .ThenInclude(x => x.Item)
            .Where(x => x.CustomerId == customerId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query
            .OrderByDescending(x => x.OrderDate)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> CountByCustomerIdAsync(
        Guid customerId,
        OrderStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        IQueryable<Order> query = Context.Orders
            .Where(x => x.CustomerId == customerId);

        if (status.HasValue)
        {
            query = query.Where(x => x.Status == status.Value);
        }

        return await query.CountAsync(cancellationToken);
    }
}

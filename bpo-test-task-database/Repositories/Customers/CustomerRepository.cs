using Microsoft.EntityFrameworkCore;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Common;

namespace BpoTestTask.Database.Repositories;

public class CustomerRepository(AppDbContext context) : RepositoryBase<Customer>(context), ICustomerRepository
{
    public override async Task<List<Customer>> GetPageAsync(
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

        return await Context.Customers
            .OrderBy(x => x.Name)
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync(cancellationToken);
    }

    public async Task<Customer?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default)
    {
        return await Context.Customers
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);
    }

    public async Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default)
    {
        return await Context.Customers
            .AnyAsync(
                x => x.Code == code &&
                     (!excludeId.HasValue || x.Id != excludeId.Value),
                cancellationToken);
    }

    public async Task<bool> HasOrdersAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Orders
            .AnyAsync(x => x.CustomerId == customerId, cancellationToken);
    }

    public async Task<bool> HasUsersAsync(
        Guid customerId,
        CancellationToken cancellationToken = default)
    {
        return await Context.Users
            .AnyAsync(x => x.CustomerId == customerId, cancellationToken);
    }
}

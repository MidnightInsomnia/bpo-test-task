using BpoTestTask.Database.Models;

namespace BpoTestTask.Database.Repositories;

public interface ICustomerRepository : IRepositoryBase<Customer>
{
    Task<Customer?> GetByCodeAsync(
        string code,
        CancellationToken cancellationToken = default);

    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId = null,
        CancellationToken cancellationToken = default);

    Task<bool> HasOrdersAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);

    Task<bool> HasUsersAsync(
        Guid customerId,
        CancellationToken cancellationToken = default);
}

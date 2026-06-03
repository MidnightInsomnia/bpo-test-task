using BpoTestTask.Database.Models;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Database.Repositories;

public interface IOrderRepository : IRepositoryBase<Order>
{
    Task<Order?> GetDetailedByIdAsync(
        Guid id,
        CancellationToken cancellationToken = default);

    Task<List<Order>> GetDetailedPageAsync(
        int page,
        int size,
        CancellationToken cancellationToken = default);

    Task<List<Order>> GetByCustomerIdPageAsync(
        Guid customerId,
        OrderStatus? status = null,
        int page = 1,
        int size = 20,
        CancellationToken cancellationToken = default);

    Task<int> CountByCustomerIdAsync(
        Guid customerId,
        OrderStatus? status = null,
        CancellationToken cancellationToken = default);
}

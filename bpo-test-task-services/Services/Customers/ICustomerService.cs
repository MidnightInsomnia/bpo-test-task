using BpoTestTask.Services.Models.Requests.Customers;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Customers;
using BpoTestTask.Services.Models.Responses.Pagination;

namespace BpoTestTask.Services;

/// <summary>
/// Бизнес-операции с заказчиками.
/// </summary>
public interface ICustomerService
{
    Task<PageResponse<CustomerResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> GetByIdAsync(
        GetCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task<CustomerResponse> UpdateAsync(
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        DeleteCustomerRequest request,
        CancellationToken cancellationToken = default);
}

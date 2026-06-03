using BpoTestTask.Services.Models.Requests.Orders;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Orders;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Services;

/// <summary>
/// Бизнес-операции с заказами.
/// </summary>
public interface IOrderService
{
    Task<PageResponse<OrderResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> GetByIdAsync(
        GetOrderRequest request,
        UserRole currentUserRole,
        Guid? currentCustomerId,
        CancellationToken cancellationToken = default);

    Task<PageResponse<OrderResponse>> GetCurrentCustomerOrdersAsync(
        Guid customerId,
        GetCurrentCustomerOrdersRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> CreateAsync(
        Guid customerId,
        CreateOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> ConfirmAsync(
        ConfirmOrderRequest request,
        CancellationToken cancellationToken = default);

    Task<OrderResponse> CompleteAsync(
        CompleteOrderRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteCurrentCustomerOrderAsync(
        DeleteOrderRequest request,
        Guid currentCustomerId,
        CancellationToken cancellationToken = default);
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BpoTestTask.Services;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Orders;
using BpoTestTask.Services.Models.Responses.Orders;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Models.Enums;
using BpoTestTask.Api.Extensions;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/orders")]
public class OrdersController(IOrderService orderService) : ControllerBase
{

    /// <summary>
    /// Получить список всех заказов.
    /// </summary>
    [HttpPost("list")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<PageResponse<OrderResponse>>> GetPage(
        [FromBody] PageRequest request,
        CancellationToken cancellationToken)
    {
        var orders = await orderService.GetPageAsync(request, cancellationToken);

        return Ok(orders);
    }

    /// <summary>
    /// Получить список заказов текущего заказчика.
    /// </summary>
    [HttpPost("my-list")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<ActionResult<PageResponse<OrderResponse>>> GetCurrentCustomerOrders(
        [FromBody] GetCurrentCustomerOrdersRequest request,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetCustomerId();

        var orders = await orderService.GetCurrentCustomerOrdersAsync(
            customerId,
            request,
            cancellationToken);

        return Ok(orders);
    }

    /// <summary>
    /// Получить заказ по идентификатору.
    /// </summary>
    [HttpPost("get")]
    [Authorize(Roles = nameof(UserRole.Manager) + "," + nameof(UserRole.Customer))]
    public async Task<ActionResult<OrderResponse>> GetById(
        [FromBody] GetOrderRequest request,
        CancellationToken cancellationToken)
    {
        var role = User.GetUserRole();
        var customerId = User.GetCustomerIdOrNull();

        var order = await orderService.GetByIdAsync(
            request,
            role,
            customerId,
            cancellationToken);

        return Ok(order);
    }

    /// <summary>
    /// Создать заказ от имени текущего заказчика.
    /// </summary>
    [HttpPost("create")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<ActionResult<OrderResponse>> Create(
        [FromBody] CreateOrderRequest request,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetCustomerId();

        var order = await orderService.CreateAsync(
            customerId,
            request,
            cancellationToken);

        return Ok(order);
    }

    /// <summary>
    /// Подтвердить заказ и назначить дату отгрузки.
    /// </summary>
    [HttpPost("confirm")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<OrderResponse>> Confirm(
        [FromBody] ConfirmOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await orderService.ConfirmAsync(
            request,
            cancellationToken);

        return Ok(order);
    }

    /// <summary>
    /// Завершить выполнение заказа.
    /// </summary>
    [HttpPost("complete")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<OrderResponse>> Complete(
        [FromBody] CompleteOrderRequest request,
        CancellationToken cancellationToken)
    {
        var order = await orderService.CompleteAsync(
            request,
            cancellationToken);

        return Ok(order);
    }

    /// <summary>
    /// Удалить свой новый заказ.
    /// </summary>
    [HttpPost("delete")]
    [Authorize(Roles = nameof(UserRole.Customer))]
    public async Task<IActionResult> DeleteCurrentCustomerOrder(
        [FromBody] DeleteOrderRequest request,
        CancellationToken cancellationToken)
    {
        var customerId = User.GetCustomerId();

        await orderService.DeleteCurrentCustomerOrderAsync(
            request,
            customerId,
            cancellationToken);

        return NoContent();
    }
}

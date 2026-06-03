using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BpoTestTask.Services;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Customers;
using BpoTestTask.Services.Models.Responses.Customers;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Authorize(Roles = nameof(UserRole.Manager))]
public class CustomersController(ICustomerService customerService) : ControllerBase
{

    /// <summary>
    /// Получить список заказчиков.
    /// </summary>
    [HttpPost("list")]
    public async Task<ActionResult<PageResponse<CustomerResponse>>> GetPage(
        [FromBody] PageRequest request,
        CancellationToken cancellationToken)
    {
        var customers = await customerService.GetPageAsync(request, cancellationToken);

        return Ok(customers);
    }

    /// <summary>
    /// Получить заказчика по идентификатору.
    /// </summary>
    [HttpPost("get")]
    public async Task<ActionResult<CustomerResponse>> GetById(
        [FromBody] GetCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await customerService.GetByIdAsync(request, cancellationToken);

        return Ok(customer);
    }

    /// <summary>
    /// Создать заказчика.
    /// </summary>
    [HttpPost("create")]
    public async Task<ActionResult<CustomerResponse>> Create(
        [FromBody] CreateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await customerService.CreateAsync(request, cancellationToken);

        return Ok(customer);
    }

    /// <summary>
    /// Обновить данные заказчика.
    /// </summary>
    [HttpPost("update")]
    public async Task<ActionResult<CustomerResponse>> Update(
        [FromBody] UpdateCustomerRequest request,
        CancellationToken cancellationToken)
    {
        var customer = await customerService.UpdateAsync(request, cancellationToken);

        return Ok(customer);
    }

    /// <summary>
    /// Удалить заказчика.
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete(
        [FromBody] DeleteCustomerRequest request,
        CancellationToken cancellationToken)
    {
        await customerService.DeleteAsync(request, cancellationToken);

        return NoContent();
    }
}

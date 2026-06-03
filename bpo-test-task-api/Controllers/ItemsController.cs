using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BpoTestTask.Services;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Items;
using BpoTestTask.Services.Models.Responses.Items;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/items")]
public class ItemsController(IItemService itemService) : ControllerBase
{

    /// <summary>
    /// Получить список товаров.
    /// </summary>
    [HttpPost("list")]
    [Authorize(Roles = nameof(UserRole.Manager) + "," + nameof(UserRole.Customer))]
    public async Task<ActionResult<PageResponse<ItemResponse>>> GetPage(
        [FromBody] PageRequest request,
        CancellationToken cancellationToken)
    {
        var items = await itemService.GetPageAsync(request, cancellationToken);

        return Ok(items);
    }

    /// <summary>
    /// Получить товар по идентификатору.
    /// </summary>
    [HttpPost("get")]
    [Authorize(Roles = nameof(UserRole.Manager) + "," + nameof(UserRole.Customer))]
    public async Task<ActionResult<ItemResponse>> GetById(
        [FromBody] GetItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await itemService.GetByIdAsync(request, cancellationToken);

        return Ok(item);
    }

    /// <summary>
    /// Создать товар.
    /// </summary>
    [HttpPost("create")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<ItemResponse>> Create(
        [FromBody] CreateItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await itemService.CreateAsync(request, cancellationToken);

        return Ok(item);
    }

    /// <summary>
    /// Обновить данные товара.
    /// </summary>
    [HttpPost("update")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<ActionResult<ItemResponse>> Update(
        [FromBody] UpdateItemRequest request,
        CancellationToken cancellationToken)
    {
        var item = await itemService.UpdateAsync(request, cancellationToken);

        return Ok(item);
    }

    /// <summary>
    /// Удалить товар.
    /// </summary>
    [HttpPost("delete")]
    [Authorize(Roles = nameof(UserRole.Manager))]
    public async Task<IActionResult> Delete(
        [FromBody] DeleteItemRequest request,
        CancellationToken cancellationToken)
    {
        await itemService.DeleteAsync(request, cancellationToken);

        return NoContent();
    }
}

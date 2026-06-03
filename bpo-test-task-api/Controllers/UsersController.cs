using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using BpoTestTask.Services;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Users;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Services.Models.Responses.Users;
using BpoTestTask.Models.Enums;
using BpoTestTask.Api.Extensions;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = nameof(UserRole.Manager))]
public class UsersController(IUserService userService) : ControllerBase
{

    /// <summary>
    /// Получить список пользователей.
    /// </summary>
    [HttpPost("list")]
    public async Task<ActionResult<PageResponse<UserResponse>>> GetPage(
        [FromBody] PageRequest request,
        CancellationToken cancellationToken)
    {
        var users = await userService.GetPageAsync(request, cancellationToken);

        return Ok(users);
    }

    /// <summary>
    /// Получить пользователя по идентификатору.
    /// </summary>
    [HttpPost("get")]
    public async Task<ActionResult<UserResponse>> GetById(
        [FromBody] GetUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userService.GetByIdAsync(request, cancellationToken);

        return Ok(user);
    }

    /// <summary>
    /// Создать пользователя.
    /// </summary>
    [HttpPost("create")]
    public async Task<ActionResult<UserResponse>> Create(
        [FromBody] CreateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userService.CreateAsync(request, cancellationToken);

        return Ok(user);
    }

    /// <summary>
    /// Обновить данные пользователя.
    /// </summary>
    [HttpPost("update")]
    public async Task<ActionResult<UserResponse>> Update(
        [FromBody] UpdateUserRequest request,
        CancellationToken cancellationToken)
    {
        var user = await userService.UpdateAsync(request, cancellationToken);

        return Ok(user);
    }

    /// <summary>
    /// Удалить пользователя.
    /// </summary>
    [HttpPost("delete")]
    public async Task<IActionResult> Delete(
        [FromBody] DeleteUserRequest request,
        CancellationToken cancellationToken)
    {
        var currentUserId = User.GetUserId();

        await userService.DeleteAsync(
            request,
            currentUserId,
            cancellationToken);

        return NoContent();
    }
}

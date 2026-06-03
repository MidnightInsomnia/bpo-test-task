using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Users;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Services.Models.Responses.Users;

namespace BpoTestTask.Services;

/// <summary>
/// Бизнес-операции с пользователями.
/// </summary>
public interface IUserService
{
    Task<PageResponse<UserResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default);

    Task<UserResponse> GetByIdAsync(
        GetUserRequest request,
        CancellationToken cancellationToken = default);

    Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default);

    Task<UserResponse> UpdateAsync(
        UpdateUserRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        DeleteUserRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default);
}

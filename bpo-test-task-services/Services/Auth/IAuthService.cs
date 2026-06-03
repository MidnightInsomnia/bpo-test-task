using BpoTestTask.Services.Models.Requests.Auth;
using BpoTestTask.Services.Models.Responses.Auth;

namespace BpoTestTask.Services.Auth;

/// <summary>
/// Авторизация и управление сессиями.
/// </summary>
public interface IAuthService
{
    Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default);

    Task<LoginResponse> RefreshAsync(
        RefreshRequest request,
        CancellationToken cancellationToken = default);

    Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default);

    Task<int> DeleteExpiredSessionsAsync(
        CancellationToken cancellationToken = default);
}

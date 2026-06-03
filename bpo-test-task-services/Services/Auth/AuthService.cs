using Microsoft.Extensions.Options;
using BpoTestTask.Services.Models.Requests.Auth;
using BpoTestTask.Services.Models.Responses.Auth;
using BpoTestTask.Database.Models;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Exceptions;
using BpoTestTask.Models.Authentication;
using BpoTestTask.Utils;

namespace BpoTestTask.Services.Auth;

public class AuthService(
    IUserRepository userRepository,
    IJwtTokenService jwtTokenService,
    IOptions<JwtOptions> options)
    : IAuthService
{
    private readonly JwtOptions _options = options.Value;

    public async Task<LoginResponse> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedLogin = (request.Login ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(normalizedLogin))
        {
            throw new ValidationAppException("Login is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Password))
        {
            throw new ValidationAppException("Password is required.");
        }

        var user = await userRepository.GetByLoginAsync(
            normalizedLogin,
            cancellationToken);

        if (user is null)
        {
            throw new UnauthorizedAppException("Login or password is not correct.");
        }

        if (!user.IsActive)
        {
            throw new UnauthorizedAppException("User is disabled.");
        }

        var passwordIsValid = HashUtils.VerifyHashFromString(
            request.Password,
            user.PasswordHash);

        if (!passwordIsValid)
        {
            throw new UnauthorizedAppException("Login or password is not correct.");
        }

        return await CreateSessionAsync(user, cancellationToken);
    }

    public async Task<LoginResponse> RefreshAsync(
        RefreshRequest request,
        CancellationToken cancellationToken = default)
    {
        var normalizedRefreshToken = (request.RefreshToken ?? string.Empty).Trim();
        var session = await userRepository.GetSessionByRefreshTokenAsync(
            normalizedRefreshToken,
            cancellationToken);

        if (session is null || session.RefreshTokenExpiry <= DateTime.UtcNow)
        {
            throw new UnauthorizedAppException("Invalid token.");
        }

        if (!session.User.IsActive)
        {
            throw new UnauthorizedAppException("User is disabled.");
        }

        var accessToken = jwtTokenService.CreateAccessToken(session.User);

        session.JwtToken = accessToken.AccessToken;
        session.RefreshToken = jwtTokenService.CreateRefreshToken();
        session.RefreshTokenExpiry = DateTime.UtcNow.AddDays(_options.RefreshTokenLifetimeDays);

        var updatedSession = await userRepository.UpdateSessionAsync(
            session,
            cancellationToken);

        return new LoginResponse
        {
            AccessToken = updatedSession.JwtToken,
            RefreshToken = updatedSession.RefreshToken,
            ExpiresAtUtc = accessToken.ExpiresAtUtc,
            Role = updatedSession.User.Role.ToString(),
            CustomerId = updatedSession.User.CustomerId
        };
    }

    public async Task LogoutAsync(
        string refreshToken,
        CancellationToken cancellationToken = default)
    {
        var normalizedRefreshToken = (refreshToken ?? string.Empty).Trim();
        var deletedCount = await userRepository.DeleteSessionByRefreshTokenAsync(
            normalizedRefreshToken,
            cancellationToken);

        if (deletedCount == 0)
        {
            throw new UnauthorizedAppException("Invalid token.");
        }
    }

    public async Task<int> DeleteExpiredSessionsAsync(
        CancellationToken cancellationToken = default)
    {
        return await userRepository.DeleteExpiredSessionsAsync(
            DateTime.UtcNow,
            cancellationToken);
    }

    private async Task<LoginResponse> CreateSessionAsync(
        User user,
        CancellationToken cancellationToken)
    {
        var accessToken = jwtTokenService.CreateAccessToken(user);
        var refreshToken = jwtTokenService.CreateRefreshToken();

        await userRepository.CreateSessionAsync(
            new UserSession
            {
                UserId = user.Id,
                JwtToken = accessToken.AccessToken,
                RefreshToken = refreshToken,
                RefreshTokenExpiry = DateTime.UtcNow.AddDays(_options.RefreshTokenLifetimeDays)
            },
            cancellationToken);

        return new LoginResponse
        {
            AccessToken = accessToken.AccessToken,
            RefreshToken = refreshToken,
            ExpiresAtUtc = accessToken.ExpiresAtUtc,
            Role = user.Role.ToString(),
            CustomerId = user.CustomerId
        };
    }
}

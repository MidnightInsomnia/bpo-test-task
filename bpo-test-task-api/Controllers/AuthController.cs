using Microsoft.AspNetCore.Mvc;
using BpoTestTask.Services.Models.Requests.Auth;
using BpoTestTask.Services.Models.Responses.Auth;
using BpoTestTask.Services.Auth;
using BpoTestTask.Exceptions;
using BpoTestTask.Models.EnvConfigs;

namespace BpoTestTask.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController(IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.LoginAsync(request, cancellationToken);

        AppendAuthCookies(response);
        return Ok(response);
    }

    [HttpPost("refresh")]
    public async Task<ActionResult<LoginResponse>> Refresh(
        [FromBody] RefreshRequest request,
        CancellationToken cancellationToken)
    {
        var response = await authService.RefreshAsync(request, cancellationToken);

        AppendAuthCookies(response);
        return Ok(response);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(
        [FromBody] LogoutRequest? request,
        CancellationToken cancellationToken)
    {
        var refreshToken = request?.RefreshToken;
        if (string.IsNullOrWhiteSpace(refreshToken)
            && Request.Cookies.TryGetValue(
                AuthCookieEnvConfig.RefreshTokenCookieName,
                out var cookieRefreshToken))
        {
            refreshToken = cookieRefreshToken;
        }

        if (string.IsNullOrWhiteSpace(refreshToken))
        {
            throw new UnauthorizedAppException("Invalid token.");
        }

        await authService.LogoutAsync(refreshToken, cancellationToken);

        DeleteAuthCookies();
        return Ok();
    }

    private void AppendAuthCookies(LoginResponse response)
    {
        var cookieOptions = CreateAuthCookieOptions();

        Response.Cookies.Append(
            AuthCookieEnvConfig.JwtTokenCookieName,
            response.AccessToken,
            cookieOptions);

        Response.Cookies.Append(
            AuthCookieEnvConfig.RefreshTokenCookieName,
            response.RefreshToken,
            cookieOptions);
    }

    private void DeleteAuthCookies()
    {
        var cookieOptions = CreateAuthCookieOptions();

        Response.Cookies.Delete(
            AuthCookieEnvConfig.JwtTokenCookieName,
            cookieOptions);
        Response.Cookies.Delete(
            AuthCookieEnvConfig.RefreshTokenCookieName,
            cookieOptions);
    }

    private CookieOptions CreateAuthCookieOptions()
    {
        return new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict
        };
    }
}

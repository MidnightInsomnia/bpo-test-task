using System.Security.Claims;
using BpoTestTask.Exceptions;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Api.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(value, out var userId))
        {
            throw new UnauthorizedAppException("Некорректный пользовательский токен.");
        }

        return userId;
    }

    public static UserRole GetUserRole(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue(ClaimTypes.Role);

        if (!Enum.TryParse<UserRole>(value, out var role))
        {
            throw new UnauthorizedAppException("Некорректная роль пользователя.");
        }

        return role;
    }

    public static Guid GetCustomerId(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("customerId");

        if (!Guid.TryParse(value, out var customerId))
        {
            throw new UnauthorizedAppException("В токене отсутствует CustomerId.");
        }

        return customerId;
    }

    public static Guid? GetCustomerIdOrNull(this ClaimsPrincipal user)
    {
        var value = user.FindFirstValue("customerId");

        return Guid.TryParse(value, out var customerId)
            ? customerId
            : null;
    }
}
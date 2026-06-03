using BpoTestTask.Database.Repositories;
using BpoTestTask.Services;
using BpoTestTask.Services.Base;
using BpoTestTask.Exceptions;
using BpoTestTask.Utils;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Requests.Users;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Services.Models.Responses.Users;
using BpoTestTask.Database.Models;
using BpoTestTask.Models.Enums;

namespace BpoTestTask.Services;

public class UserService(
    IUserRepository userRepository,
    ICustomerRepository customerRepository)
    : ServiceBase<User>(userRepository), IUserService
{
    public async Task<PageResponse<UserResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = await userRepository.GetPageWithCustomersAsync(
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            cancellationToken);

        var users = page
            .Select(MapToResponse)
            .ToList();

        var totalCount = await userRepository.CountAsync(cancellationToken);

        return PageResponse<UserResponse>.Create(
            users,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<UserResponse> GetByIdAsync(
        GetUserRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id пользователя обязателен.");
        }

        var user = await userRepository.GetByIdWithCustomerAsync(
            request.Id,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundAppException("Пользователь не найден.");
        }

        return MapToResponse(user);
    }

    public async Task<UserResponse> CreateAsync(
        CreateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateLogin(request.Login);
        ValidatePassword(request.Password);

        var role = ParseRole(request.Role);

        await ValidateCustomerBindingAsync(
            role,
            request.CustomerId,
            cancellationToken);

        var normalizedLogin = request.Login.Trim();

        var loginAlreadyExists = await userRepository.ExistsByLoginAsync(
            normalizedLogin,
            cancellationToken: cancellationToken);

        if (loginAlreadyExists)
        {
            throw new ConflictAppException("Пользователь с таким логином уже существует.");
        }

        var user = new User
        {
            Login = normalizedLogin,
            PasswordHash = HashUtils.CreateHashFromString(request.Password),
            Role = role,
            CustomerId = role == UserRole.Customer ? request.CustomerId : null,
            IsActive = true
        };

        await userRepository.AddAsync(user, cancellationToken);
        await userRepository.SaveChangesAsync(cancellationToken);

        var createdUser = await userRepository.GetByIdWithCustomerAsync(
            user.Id,
            cancellationToken);

        return MapToResponse(createdUser!);
    }

    public async Task<UserResponse> UpdateAsync(
        UpdateUserRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id пользователя обязателен.");
        }

        ValidateLogin(request.Login);

        var role = ParseRole(request.Role);

        await ValidateCustomerBindingAsync(
            role,
            request.CustomerId,
            cancellationToken);

        var user = await userRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundAppException("Пользователь не найден.");
        }

        var normalizedLogin = request.Login.Trim();

        var loginAlreadyExists = await userRepository.ExistsByLoginAsync(
            normalizedLogin,
            excludeId: request.Id,
            cancellationToken);

        if (loginAlreadyExists)
        {
            throw new ConflictAppException("Пользователь с таким логином уже существует.");
        }

        user.Login = normalizedLogin;
        user.Role = role;
        user.CustomerId = role == UserRole.Customer ? request.CustomerId : null;
        user.IsActive = request.IsActive;

        userRepository.Update(user);
        await userRepository.SaveChangesAsync(cancellationToken);

        var updatedUser = await userRepository.GetByIdWithCustomerAsync(
            user.Id,
            cancellationToken);

        return MapToResponse(updatedUser!);
    }

    public async Task DeleteAsync(
        DeleteUserRequest request,
        Guid currentUserId,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id пользователя обязателен.");
        }

        if (request.Id == currentUserId)
        {
            throw new ConflictAppException("Нельзя удалить текущего пользователя.");
        }

        var user = await userRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (user is null)
        {
            throw new NotFoundAppException("Пользователь не найден.");
        }

        userRepository.Delete(user);
        await userRepository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateLogin(string login)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ValidationAppException("Логин обязателен.");
        }

        if (login.Trim().Length > 100)
        {
            throw new ValidationAppException("Логин не должен быть длиннее 100 символов.");
        }
    }

    private static void ValidatePassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            throw new ValidationAppException("Пароль обязателен.");
        }

        if (password.Length < 6)
        {
            throw new ValidationAppException("Пароль должен быть не короче 6 символов.");
        }
    }

    private static UserRole ParseRole(string role)
    {
        if (string.IsNullOrWhiteSpace(role))
        {
            throw new ValidationAppException("Роль пользователя обязательна.");
        }

        var parsed = Enum.TryParse<UserRole>(
            role.Trim(),
            ignoreCase: true,
            out var userRole);

        if (!parsed)
        {
            throw new ValidationAppException("Некорректная роль пользователя.");
        }

        return userRole;
    }

    private async Task ValidateCustomerBindingAsync(
        UserRole role,
        Guid? customerId,
        CancellationToken cancellationToken)
    {
        if (role == UserRole.Manager)
        {
            return;
        }

        if (!customerId.HasValue || customerId.Value == Guid.Empty)
        {
            throw new ValidationAppException("Пользователь-заказчик должен быть привязан к заказчику.");
        }

        var customer = await customerRepository.GetByIdAsync(
            customerId.Value,
            cancellationToken);

        if (customer is null)
        {
            throw new NotFoundAppException("Заказчик для пользователя не найден.");
        }
    }

    private static UserResponse MapToResponse(User user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Login = user.Login,
            Role = user.Role.ToString(),
            CustomerId = user.CustomerId,
            CustomerName = user.Customer?.Name,
            IsActive = user.IsActive
        };
    }
}

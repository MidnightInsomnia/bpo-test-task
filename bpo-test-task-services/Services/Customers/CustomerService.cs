using System.Text.RegularExpressions;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Services;
using BpoTestTask.Services.Base;
using BpoTestTask.Exceptions;
using BpoTestTask.Services.Models.Requests.Customers;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Customers;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Database.Models;

namespace BpoTestTask.Services;

public class CustomerService(ICustomerRepository customerRepository)
    : ServiceBase<Customer>(customerRepository), ICustomerService
{
    private static readonly Regex CustomerCodeRegex = new(
        @"^\d{4}-\d{4}$",
        RegexOptions.Compiled);

    public async Task<PageResponse<CustomerResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = await customerRepository.GetPageAsync(
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            cancellationToken);

        var customers = page
            .Select(MapToResponse)
            .ToList();

        var totalCount = await customerRepository.CountAsync(cancellationToken);

        return PageResponse<CustomerResponse>.Create(
            customers,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<CustomerResponse> GetByIdAsync(
        GetCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказчика обязателен.");
        }

        var customer = await customerRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (customer is null)
        {
            throw new NotFoundAppException("Заказчик не найден.");
        }

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> CreateAsync(
        CreateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCreateOrUpdateRequest(
            request.Name,
            request.Code,
            request.Address,
            request.Discount);

        var normalizedCode = request.Code.Trim();

        var codeAlreadyExists = await customerRepository.ExistsByCodeAsync(
            normalizedCode,
            cancellationToken: cancellationToken);

        if (codeAlreadyExists)
        {
            throw new ConflictAppException("Заказчик с таким кодом уже существует.");
        }

        var customer = new Customer
        {
            Name = request.Name.Trim(),
            Code = normalizedCode,
            Address = request.Address.Trim(),
            Discount = NormalizeDiscount(request.Discount)
        };

        await customerRepository.AddAsync(customer, cancellationToken);
        await customerRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> UpdateAsync(
        UpdateCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказчика обязателен.");
        }

        ValidateCreateOrUpdateRequest(
            request.Name,
            request.Code,
            request.Address,
            request.Discount);

        var customer = await customerRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (customer is null)
        {
            throw new NotFoundAppException("Заказчик не найден.");
        }

        var normalizedCode = request.Code.Trim();

        var codeAlreadyExists = await customerRepository.ExistsByCodeAsync(
            normalizedCode,
            excludeId: request.Id,
            cancellationToken);

        if (codeAlreadyExists)
        {
            throw new ConflictAppException("Заказчик с таким кодом уже существует.");
        }

        customer.Name = request.Name.Trim();
        customer.Code = normalizedCode;
        customer.Address = request.Address.Trim();
        customer.Discount = NormalizeDiscount(request.Discount);

        customerRepository.Update(customer);
        await customerRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(customer);
    }

    public async Task DeleteAsync(
        DeleteCustomerRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id заказчика обязателен.");
        }

        var customer = await customerRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (customer is null)
        {
            throw new NotFoundAppException("Заказчик не найден.");
        }

        var hasOrders = await customerRepository.HasOrdersAsync(
            request.Id,
            cancellationToken);

        if (hasOrders)
        {
            throw new ConflictAppException("Нельзя удалить заказчика, у которого есть заказы.");
        }

        var hasUsers = await customerRepository.HasUsersAsync(
            request.Id,
            cancellationToken);

        if (hasUsers)
        {
            throw new ConflictAppException("Нельзя удалить заказчика, к которому привязаны пользователи.");
        }

        customerRepository.Delete(customer);
        await customerRepository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateCreateOrUpdateRequest(
        string name,
        string code,
        string address,
        decimal? discount)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationAppException("Наименование заказчика обязательно.");
        }

        if (name.Trim().Length > 200)
        {
            throw new ValidationAppException("Наименование заказчика не должно быть длиннее 200 символов.");
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ValidationAppException("Код заказчика обязателен.");
        }

        if (!CustomerCodeRegex.IsMatch(code.Trim()))
        {
            throw new ValidationAppException("Код заказчика должен быть в формате XXXX-YYYY.");
        }

        if (string.IsNullOrWhiteSpace(address))
        {
            throw new ValidationAppException("Адрес заказчика обязателен.");
        }

        if (address.Trim().Length > 500)
        {
            throw new ValidationAppException("Адрес заказчика не должен быть длиннее 500 символов.");
        }

        if (discount is < 0 or > 100)
        {
            throw new ValidationAppException("Скидка должна быть от 0 до 100.");
        }
    }

    private static decimal? NormalizeDiscount(decimal? discount)
    {
        if (!discount.HasValue || discount.Value == 0)
        {
            return null;
        }

        return discount.Value;
    }

    private static CustomerResponse MapToResponse(Customer customer)
    {
        return new CustomerResponse
        {
            Id = customer.Id,
            Name = customer.Name,
            Code = customer.Code,
            Address = customer.Address,
            Discount = customer.Discount
        };
    }
}

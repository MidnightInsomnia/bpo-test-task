using System.Text.RegularExpressions;
using BpoTestTask.Database.Repositories;
using BpoTestTask.Services;
using BpoTestTask.Services.Base;
using BpoTestTask.Exceptions;
using BpoTestTask.Services.Models.Requests.Items;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Items;
using BpoTestTask.Services.Models.Responses.Pagination;
using BpoTestTask.Database.Models;

namespace BpoTestTask.Services;

public class ItemService(IItemRepository itemRepository)
    : ServiceBase<Item>(itemRepository), IItemService
{
    private static readonly Regex ItemCodeRegex = new(
        @"^\d{2}-\d{4}-[A-Z]{2}\d{2}$",
        RegexOptions.Compiled);

    public async Task<PageResponse<ItemResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default)
    {
        var page = await itemRepository.GetPageAsync(
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            cancellationToken);

        var items = page
            .Select(MapToResponse)
            .ToList();

        var totalCount = await itemRepository.CountAsync(cancellationToken);

        return PageResponse<ItemResponse>.Create(
            items,
            request.NormalizedPageNumber,
            request.NormalizedPageSize,
            totalCount);
    }

    public async Task<ItemResponse> GetByIdAsync(
        GetItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id товара обязателен.");
        }

        var item = await itemRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (item is null)
        {
            throw new NotFoundAppException("Товар не найден.");
        }

        return MapToResponse(item);
    }

    public async Task<ItemResponse> CreateAsync(
        CreateItemRequest request,
        CancellationToken cancellationToken = default)
    {
        ValidateCreateOrUpdateRequest(
            request.Code,
            request.Name,
            request.Price,
            request.Category);

        var normalizedCode = request.Code.Trim();

        var codeAlreadyExists = await itemRepository.ExistsByCodeAsync(
            normalizedCode,
            cancellationToken: cancellationToken);

        if (codeAlreadyExists)
        {
            throw new ConflictAppException("Товар с таким кодом уже существует.");
        }

        var item = new Item
        {
            Code = normalizedCode,
            Name = request.Name.Trim(),
            Price = request.Price,
            Category = request.Category.Trim()
        };

        await itemRepository.AddAsync(item, cancellationToken);
        await itemRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(item);
    }

    public async Task<ItemResponse> UpdateAsync(
        UpdateItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id товара обязателен.");
        }

        ValidateCreateOrUpdateRequest(
            request.Code,
            request.Name,
            request.Price,
            request.Category);

        var item = await itemRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (item is null)
        {
            throw new NotFoundAppException("Товар не найден.");
        }

        var normalizedCode = request.Code.Trim();

        var codeAlreadyExists = await itemRepository.ExistsByCodeAsync(
            normalizedCode,
            excludeId: request.Id,
            cancellationToken);

        if (codeAlreadyExists)
        {
            throw new ConflictAppException("Товар с таким кодом уже существует.");
        }

        item.Code = normalizedCode;
        item.Name = request.Name.Trim();
        item.Price = request.Price;
        item.Category = request.Category.Trim();

        itemRepository.Update(item);
        await itemRepository.SaveChangesAsync(cancellationToken);

        return MapToResponse(item);
    }

    public async Task DeleteAsync(
        DeleteItemRequest request,
        CancellationToken cancellationToken = default)
    {
        if (request.Id == Guid.Empty)
        {
            throw new ValidationAppException("Id товара обязателен.");
        }

        var item = await itemRepository.GetByIdAsync(
            request.Id,
            cancellationToken);

        if (item is null)
        {
            throw new NotFoundAppException("Товар не найден.");
        }

        var hasOrderItems = await itemRepository.HasOrderItemsAsync(
            request.Id,
            cancellationToken);

        if (hasOrderItems)
        {
            throw new ConflictAppException("Нельзя удалить товар, который уже используется в заказах.");
        }

        itemRepository.Delete(item);
        await itemRepository.SaveChangesAsync(cancellationToken);
    }

    private static void ValidateCreateOrUpdateRequest(
        string code,
        string name,
        decimal price,
        string category)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ValidationAppException("Код товара обязателен.");
        }

        if (!ItemCodeRegex.IsMatch(code.Trim()))
        {
            throw new ValidationAppException("Код товара должен быть в формате XX-XXXX-YYXX.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ValidationAppException("Наименование товара обязательно.");
        }

        if (name.Trim().Length > 200)
        {
            throw new ValidationAppException("Наименование товара не должно быть длиннее 200 символов.");
        }

        if (price <= 0)
        {
            throw new ValidationAppException("Цена товара должна быть больше 0.");
        }

        if (string.IsNullOrWhiteSpace(category))
        {
            throw new ValidationAppException("Категория товара обязательна.");
        }

        if (category.Trim().Length > 30)
        {
            throw new ValidationAppException("Категория товара не должна быть длиннее 30 символов.");
        }
    }

    private static ItemResponse MapToResponse(Item item)
    {
        return new ItemResponse
        {
            Id = item.Id,
            Code = item.Code,
            Name = item.Name,
            Price = item.Price,
            Category = item.Category
        };
    }
}

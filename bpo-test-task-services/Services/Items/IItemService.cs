using BpoTestTask.Services.Models.Requests.Items;
using BpoTestTask.Services.Models.Requests.Pagination;
using BpoTestTask.Services.Models.Responses.Items;
using BpoTestTask.Services.Models.Responses.Pagination;

namespace BpoTestTask.Services;

/// <summary>
/// Бизнес-операции с товарами.
/// </summary>
public interface IItemService
{
    Task<PageResponse<ItemResponse>> GetPageAsync(
        PageRequest request,
        CancellationToken cancellationToken = default);

    Task<ItemResponse> GetByIdAsync(
        GetItemRequest request,
        CancellationToken cancellationToken = default);

    Task<ItemResponse> CreateAsync(
        CreateItemRequest request,
        CancellationToken cancellationToken = default);

    Task<ItemResponse> UpdateAsync(
        UpdateItemRequest request,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        DeleteItemRequest request,
        CancellationToken cancellationToken = default);
}

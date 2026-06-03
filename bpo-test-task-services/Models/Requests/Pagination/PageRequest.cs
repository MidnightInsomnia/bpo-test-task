namespace BpoTestTask.Services.Models.Requests.Pagination;

using BpoTestTask.Models.Common;

/// <summary>
/// Запрос страницы списка.
/// </summary>
public class PageRequest
{
    public int PageNumber { get; set; } = 1;

    public int PageSize { get; set; } = PaginationDefaults.DefaultPageSize;

    public int NormalizedPageNumber => PageNumber < 1 ? 1 : PageNumber;

    public int NormalizedPageSize => PageSize is < 1 or > PaginationDefaults.MaxPageSize
        ? PaginationDefaults.DefaultPageSize
        : PageSize;
}

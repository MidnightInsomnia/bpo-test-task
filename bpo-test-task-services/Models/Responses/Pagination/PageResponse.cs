namespace BpoTestTask.Services.Models.Responses.Pagination;

using BpoTestTask.Models.Common;

/// <summary>
/// Страница данных с метаданными навигации.
/// </summary>
public class PageResponse<T>
{
    public int PageNumber { get; set; }

    public int PageSize { get; set; }

    public int TotalCount { get; set; }

    public int TotalPages => PageSize == 0
        ? 0
        : (int)Math.Ceiling((double)TotalCount / PageSize);

    public bool HasNextPage => PageNumber < TotalPages;

    public bool HasPreviousPage => PageNumber > 1;

    public List<T> Items { get; set; } = new();

    public static PageResponse<T> Create(
        List<T> items,
        int page,
        int size,
        int totalCount)
    {
        if (page < 1)
        {
            page = 1;
        }

        if (size is < 1 or > PaginationDefaults.MaxPageSize)
        {
            size = PaginationDefaults.DefaultPageSize;
        }

        return new PageResponse<T>
        {
            Items = items,
            PageNumber = page,
            PageSize = size,
            TotalCount = totalCount
        };
    }
}

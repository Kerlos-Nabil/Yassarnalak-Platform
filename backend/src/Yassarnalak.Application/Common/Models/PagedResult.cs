namespace Yassarnalak.Application.Common.Models;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();

    public int Page { get; init; }

    public int PageSize { get; init; }

    public int TotalCount { get; init; }


    private int? _totalPages;
    public int TotalPages
    {
        get => _totalPages ?? (PageSize <= 0
            ? 0
            : (int)Math.Ceiling(TotalCount / (double)PageSize));
        set => _totalPages = value;
    }
    public static PagedResult<T> Create(IReadOnlyList<T> items, int page, int pageSize, int totalCount) =>
        new()
        {
            Items = items,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
}

public static class PaginationDefaults
{
    public const int DefaultPageSize = 12;
    public const int MaxPageSize = 50;

    public static (int Page, int PageSize) Normalize(
        int page,
        int pageSize,
        int defaultPageSize = DefaultPageSize,
        int maxPageSize = MaxPageSize)
    {
        var normalizedPage = page < 1 ? 1 : page;
        var normalizedPageSize = pageSize < 1 ? defaultPageSize : Math.Min(pageSize, maxPageSize);
        return (normalizedPage, normalizedPageSize);
    }
}

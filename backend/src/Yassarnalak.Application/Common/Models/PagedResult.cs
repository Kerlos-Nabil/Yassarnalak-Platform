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

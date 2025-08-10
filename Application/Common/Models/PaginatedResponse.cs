namespace Application.Common.Models;

public sealed record PaginatedResponse<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int PageSize,
    int PageNumber
)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    public bool HasNextPage => PageNumber < TotalPages;
    public bool HasPreviousPage => PageNumber > 1;
}
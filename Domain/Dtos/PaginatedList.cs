namespace Domain.Dtos;

public class PaginatedList<T>(List<T> items, long totalCount)
{
    public List<T> Items { get; } = items;
    public long TotalCount { get; } = totalCount;
}

namespace Ads.Planning.Api.Models;

/// <summary>A page of results plus the total row count for the query.</summary>
public record PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = [];
    public int Total { get; init; }
    public int Page { get; init; }
    public int PageSize { get; init; }
}

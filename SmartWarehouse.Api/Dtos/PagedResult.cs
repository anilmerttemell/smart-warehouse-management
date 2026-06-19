namespace SmartWarehouse.Api.Dtos;

public class PagedResult<T>
{
    public bool Success { get; set; } = true;
    public IReadOnlyList<T> Data { get; set; } = [];
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages { get; set; }
}

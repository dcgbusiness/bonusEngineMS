namespace BonusEngineMS.Application.Shared;

/// <summary>
/// Record representing a pagination response.
/// </summary>
/// <typeparam name="T">Type</typeparam>
public record PaginationResponse<T>
{
    /// <summary>
    /// Collection of response.
    /// </summary>
    public IEnumerable<T> Enumerations { get; set; }

    /// <summary>
    /// Page size.
    /// </summary>
    public int PageSize { get; set; }

    /// <summary>
    /// Page number.
    /// </summary>
    public int PageNumber { get; set; }

    /// <summary>
    /// Total number of pages.
    /// </summary>
    public int TotalNumberOfPages { get; set; }

    /// <summary>
    /// Total number of items.
    /// </summary>
    public int TotalNumberOfItems { get; set; }
}

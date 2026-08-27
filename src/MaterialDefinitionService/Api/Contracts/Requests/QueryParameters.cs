using System.ComponentModel.DataAnnotations;

namespace MaterialDefinitionService.Api.Contracts.Requests;

/// <summary>
/// Query parameters for filtering and pagination
/// </summary>
public class QueryParameters
{
    /// <summary>
    /// Page number (1-based)
    /// </summary>
    [Range(1, int.MaxValue, ErrorMessage = "Page must be greater than 0")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Number of items per page
    /// </summary>
    [Range(1, 100, ErrorMessage = "PageSize must be between 1 and 100")]
    public int PageSize { get; set; } = 50;

    /// <summary>
    /// Search term for name or description (partial match, case-insensitive)
    /// </summary>
    public string? Search { get; set; }

    /// <summary>
    /// Sort field (name, createdOn)
    /// </summary>
    public string Sort { get; set; } = "name";

    /// <summary>
    /// Sort order (asc, desc)
    /// </summary>
    public string Order { get; set; } = "asc";
}

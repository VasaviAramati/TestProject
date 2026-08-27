namespace MaterialDefinitionService.Api.Contracts.Responses;

/// <summary>
/// Response model for MaterialDefinition
/// </summary>
public class MaterialDefinitionResponse
{
    /// <summary>
    /// Unique name identifier
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the material definition
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the material is serialized
    /// </summary>
    public bool IsSerialized { get; set; }

    /// <summary>
    /// Custom properties for the material definition
    /// </summary>
    public Dictionary<string, object>? MaterialDefinitionProperties { get; set; }

    /// <summary>
    /// UTC timestamp when the record was created
    /// </summary>
    public DateTime CreatedOn { get; set; }

    /// <summary>
    /// User who created the record
    /// </summary>
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the record was last updated
    /// </summary>
    public DateTime UpdatedOn { get; set; }

    /// <summary>
    /// User who last updated the record
    /// </summary>
    public string UpdatedBy { get; set; } = string.Empty;
}

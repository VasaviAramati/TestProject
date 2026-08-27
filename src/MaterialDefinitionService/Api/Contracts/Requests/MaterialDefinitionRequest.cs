using System.ComponentModel.DataAnnotations;

namespace MaterialDefinitionService.Api.Contracts.Requests;

/// <summary>
/// Request model for creating a new MaterialDefinition
/// </summary>
public class MaterialDefinitionRequest
{
    /// <summary>
    /// Unique name identifier for the material definition
    /// </summary>
    [Required(ErrorMessage = "Name is required")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Name must be between 1 and 200 characters")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Description of the material definition
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the material is serialized
    /// </summary>
    public bool IsSerialized { get; set; } = false;

    /// <summary>
    /// Custom properties for the material definition
    /// </summary>
    public Dictionary<string, object>? MaterialDefinitionProperties { get; set; }
}

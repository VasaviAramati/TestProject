using System.ComponentModel.DataAnnotations;

namespace MaterialDefinitionService.Api.Contracts.Requests;

/// <summary>
/// Request model for updating an existing MaterialDefinition
/// </summary>
public class UpdateMaterialDefinitionRequest
{
    /// <summary>
    /// Description of the material definition
    /// </summary>
    [MaxLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the material is serialized
    /// </summary>
    public bool? IsSerialized { get; set; }

    /// <summary>
    /// Custom properties for the material definition
    /// </summary>
    public Dictionary<string, object>? MaterialDefinitionProperties { get; set; }
}

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;

namespace MaterialDefinitionService.Domain.Entities;

/// <summary>
/// Represents a MaterialDefinition entity with audit tracking
/// </summary>
public class MaterialDefinition
{
    /// <summary>
    /// Unique name identifier (Primary Key)
    /// </summary>
    [Key]
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Detailed description of the material definition
    /// </summary>
    [MaxLength(1000)]
    public string? Description { get; set; }

    /// <summary>
    /// Indicates if the material is serialized or unserialized
    /// </summary>
    public bool IsSerialized { get; set; } = false;

    /// <summary>
    /// Flexible JSON properties specific to the material definition
    /// </summary>
    [Column(TypeName = "jsonb")]
    public string? MaterialDefinitionProperties { get; set; }

    /// <summary>
    /// UTC timestamp when the record was created
    /// </summary>
    [Required]
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who created the record (email/ID from JWT)
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string CreatedBy { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp when the record was last updated
    /// </summary>
    [Required]
    public DateTime UpdatedOn { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who last updated the record (email/ID from JWT)
    /// </summary>
    [Required]
    [MaxLength(200)]
    public string UpdatedBy { get; set; } = string.Empty;

    /// <summary>
    /// Gets the MaterialDefinitionProperties as a dictionary
    /// </summary>
    public Dictionary<string, object>? GetPropertiesAsDictionary()
    {
        if (string.IsNullOrWhiteSpace(MaterialDefinitionProperties))
            return null;

        try
        {
            return JsonSerializer.Deserialize<Dictionary<string, object>>(MaterialDefinitionProperties);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Sets the MaterialDefinitionProperties from a dictionary
    /// </summary>
    public void SetPropertiesFromDictionary(Dictionary<string, object>? properties)
    {
        if (properties == null || properties.Count == 0)
        {
            MaterialDefinitionProperties = null;
            return;
        }

        MaterialDefinitionProperties = JsonSerializer.Serialize(properties);
    }
}

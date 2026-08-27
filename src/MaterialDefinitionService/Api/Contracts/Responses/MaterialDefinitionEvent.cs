namespace MaterialDefinitionService.Api.Contracts.Responses;

/// <summary>
/// Event model for Kafka publishing
/// </summary>
public class MaterialDefinitionEvent
{
    /// <summary>
    /// Unique event identifier
    /// </summary>
    public string EventId { get; set; } = Guid.NewGuid().ToString();

    /// <summary>
    /// Type of event (MaterialDefinition.created, MaterialDefinition.updated, MaterialDefinition.deleted)
    /// </summary>
    public string EventType { get; set; } = string.Empty;

    /// <summary>
    /// MaterialDefinition name (key)
    /// </summary>
    public string MaterialDefinitionName { get; set; } = string.Empty;

    /// <summary>
    /// UTC timestamp of the event
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// User who triggered the action
    /// </summary>
    public string User { get; set; } = string.Empty;

    /// <summary>
    /// Event payload (full object for created/updated, deletion info for deleted)
    /// </summary>
    public object? Payload { get; set; }
}

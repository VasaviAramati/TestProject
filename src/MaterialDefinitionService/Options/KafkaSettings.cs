namespace MaterialDefinitionService.Options;

/// <summary>
/// Kafka messaging settings
/// </summary>
public class KafkaSettings
{
    /// <summary>
    /// Whether Kafka is enabled
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Kafka bootstrap servers (comma-separated)
    /// </summary>
    public string BootstrapServers { get; set; } = "localhost:9092";

    /// <summary>
    /// Kafka topic name
    /// </summary>
    public string Topic { get; set; } = "pfao.materialdefinition";
}

using MaterialDefinitionService.Api.Contracts.Responses;

namespace MaterialDefinitionService.Application.Interfaces;

/// <summary>
/// Interface for Kafka event publishing
/// </summary>
public interface IKafkaProducer
{
    /// <summary>
    /// Publishes an event to Kafka
    /// </summary>
    /// <param name="event">Event to publish</param>
    Task PublishAsync(MaterialDefinitionEvent @event);
}

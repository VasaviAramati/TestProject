using Confluent.Kafka;
using MaterialDefinitionService.Api.Contracts.Responses;
using MaterialDefinitionService.Application.Interfaces;
using MaterialDefinitionService.Options;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace MaterialDefinitionService.Infrastructure.Messaging;

/// <summary>
/// Kafka producer implementation for publishing events
/// </summary>
public class KafkaProducer : IKafkaProducer, IDisposable
{
    private readonly KafkaSettings _settings;
    private readonly ILogger<KafkaProducer> _logger;
    private readonly IProducer<string, string>? _producer;
    private bool _disposed;

    public KafkaProducer(IOptions<KafkaSettings> settings, ILogger<KafkaProducer> logger)
    {
        _settings = settings.Value;
        _logger = logger;

        if (_settings.Enabled)
        {
            try
            {
                var config = new ProducerConfig
                {
                    BootstrapServers = _settings.BootstrapServers,
                    Acks = Acks.All,
                    EnableIdempotence = true,
                    CompressionType = CompressionType.Snappy,
                    MessageSendMaxRetries = 3,
                    RequestTimeoutMs = 30000
                };

                _producer = new ProducerBuilder<string, string>(config).Build();
                _logger.LogInformation("Kafka producer initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to initialize Kafka producer. Running in disabled mode");
                _producer = null;
            }
        }
        else
        {
            _logger.LogInformation("Kafka is disabled via configuration");
        }
    }

    public async Task PublishAsync(MaterialDefinitionEvent @event)
    {
        if (_producer == null)
        {
            _logger.LogInformation("Kafka is disabled. Event logged: {@Event}", @event);
            return;
        }

        try
        {
            var message = new Message<string, string>
            {
                Key = @event.MaterialDefinitionName,
                Value = JsonSerializer.Serialize(@event)
            };

            var result = await _producer.ProduceAsync(_settings.Topic, message);
            
            _logger.LogInformation(
                "Event published to Kafka: Topic={Topic}, Partition={Partition}, Offset={Offset}, EventType={EventType}",
                result.Topic, result.Partition.Value, result.Offset.Value, @event.EventType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish event to Kafka: {@Event}", @event);
            // Graceful degradation - don't throw
        }
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _producer?.Flush(TimeSpan.FromSeconds(10));
        _producer?.Dispose();
        _disposed = true;

        GC.SuppressFinalize(this);
    }
}

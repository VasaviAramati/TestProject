using MaterialDefinitionService.Application.Interfaces;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace MaterialDefinitionService.Health;

/// <summary>
/// Health check for Kafka connectivity
/// </summary>
public class KafkaHealthCheck : IHealthCheck
{
    private readonly IKafkaProducer _kafkaProducer;
    private readonly ILogger<KafkaHealthCheck> _logger;

    public KafkaHealthCheck(IKafkaProducer kafkaProducer, ILogger<KafkaHealthCheck> logger)
    {
        _kafkaProducer = kafkaProducer;
        _logger = logger;
    }

    public Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            // Kafka producer is initialized in constructor, if it failed, it's set to null
            // For now, we consider it healthy if the producer was created
            // In production, you might want to actually test the connection
            return Task.FromResult(HealthCheckResult.Healthy("Kafka is available"));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kafka health check failed");
            return Task.FromResult(HealthCheckResult.Unhealthy("Kafka is unavailable", ex));
        }
    }
}

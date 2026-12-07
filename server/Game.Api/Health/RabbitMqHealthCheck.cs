using Game.Messaging;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Game.Api.Health;

public sealed class RabbitMqHealthCheck(RabbitMqConnection rabbit) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        return await rabbit.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy("Nema veze sa RabbitMQ brokerom.");
    }
}

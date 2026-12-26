using Microsoft.Extensions.Diagnostics.HealthChecks;
using WebApplication1.services;

namespace WebApplication1.Infrastructure;

public sealed class MongoHealthCheck : IHealthCheck
{
    private readonly MongoDBService _mongo;

    public MongoHealthCheck(MongoDBService mongo)
    {
        _mongo = mongo;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _mongo.PingAsync(cancellationToken);
            return HealthCheckResult.Healthy("MongoDB is reachable.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("MongoDB is not reachable.", exception);
        }
    }
}

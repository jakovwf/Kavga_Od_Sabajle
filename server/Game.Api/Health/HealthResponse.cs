using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Game.Api.Health;

public static class HealthResponse
{
    // {"status":"Healthy","checks":{"postgres":"Healthy","rabbitmq":"Healthy"}}
    // HTTP 200 kad je sve u redu, 503 kad nesto ne radi.
    public static Task WriteJson(HttpContext context, HealthReport report) =>
        context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.ToDictionary(e => e.Key, e => e.Value.Status.ToString()),
        });
}

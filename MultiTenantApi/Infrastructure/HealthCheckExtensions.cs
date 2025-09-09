using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace MultiTenantApi.Infrastructure;

/// <summary>
/// Extension methods for configuring health check endpoints
/// </summary>
public static class HealthCheckExtensions
{
    /// <summary>
    /// Maps Kubernetes-standard health check endpoints for the application
    /// </summary>
    /// <param name="app">The web application instance</param>
    /// <returns>The web application instance for method chaining</returns>
    public static WebApplication MapHealthCheckEndpoints(this WebApplication app)
    {
        // Liveness probe - used by Kubernetes to determine if the app is alive and should be restarted
        app.MapHealthChecks("/liveness", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("live") || check.Name == "api"
        });

        // Readiness probe - used by Kubernetes to determine if the app is ready to receive traffic
        app.MapHealthChecks("/readiness", new HealthCheckOptions
        {
            Predicate = check => check.Tags.Contains("database")
        });

        return app;
    }
}
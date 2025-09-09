using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using MultiTenantApi.Configuration;

namespace MultiTenantApi.Infrastructure;

public class TenantHealthCheck : IHealthCheck
{
    private readonly TenantSettings _tenantSettings;
    private readonly ILogger<TenantHealthCheck> _logger;

    public TenantHealthCheck(IOptions<TenantSettings> tenantSettings, ILogger<TenantHealthCheck> logger)
    {
        _tenantSettings = tenantSettings.Value;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, 
        CancellationToken cancellationToken = default)
    {
        try
        {
            var healthData = new Dictionary<string, object>();
            var allHealthy = true;
            var unhealthyTenants = new List<string>();

            foreach (var tenant in _tenantSettings.Tenants.Values.Where(t => t.IsActive))
            {
                try
                {
                    var client = new MongoClient(tenant.ConnectionString);
                    var database = client.GetDatabase(tenant.DatabaseName);
                    
                    // Simple ping to test connection
                    await database.RunCommandAsync<object>("{ ping: 1 }", cancellationToken: cancellationToken);
                    
                    healthData[tenant.TenantId] = new
                    {
                        status = "healthy",
                        database = tenant.DatabaseName,
                        lastCheck = DateTime.UtcNow
                    };
                    
                    _logger.LogDebug("Health check passed for tenant: {TenantId}", tenant.TenantId);
                }
                catch (Exception ex)
                {
                    allHealthy = false;
                    unhealthyTenants.Add(tenant.TenantId);
                    
                    healthData[tenant.TenantId] = new
                    {
                        status = "unhealthy",
                        error = ex.Message,
                        lastCheck = DateTime.UtcNow
                    };
                    
                    _logger.LogWarning(ex, "Health check failed for tenant: {TenantId}", tenant.TenantId);
                }
            }

            if (allHealthy)
            {
                return HealthCheckResult.Healthy("All tenant databases are accessible", healthData);
            }
            else
            {
                var message = $"Some tenant databases are not accessible: {string.Join(", ", unhealthyTenants)}";
                return HealthCheckResult.Degraded(message, data: healthData);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Health check execution failed");
            return HealthCheckResult.Unhealthy("Health check execution failed", ex);
        }
    }
}
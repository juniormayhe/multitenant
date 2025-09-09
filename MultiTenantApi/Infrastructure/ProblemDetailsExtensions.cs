using MultiTenantApi.Services;

namespace MultiTenantApi.Infrastructure;

/// <summary>
/// Extension methods for configuring RFC 7807 Problem Details with tenant-aware features
/// </summary>
public static class ProblemDetailsExtensions
{
    /// <summary>
    /// Adds and configures Problem Details services with tenant context, trace IDs, and timestamps
    /// </summary>
    /// <param name="services">The service collection</param>
    /// <returns>The service collection for method chaining</returns>
    public static IServiceCollection AddCustomProblemDetails(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                // Add tenant context to all problem details
                var tenantService = context.HttpContext.RequestServices.GetService<ITenantService>();
                if (tenantService != null && context.ProblemDetails.Extensions.ContainsKey("tenantId") == false)
                {
                    var currentTenant = tenantService.GetCurrentTenant();
                    if (!string.IsNullOrEmpty(currentTenant))
                    {
                        context.ProblemDetails.Extensions.Add("tenantId", currentTenant);
                    }
                }

                // Add trace ID
                if (context.ProblemDetails.Extensions.ContainsKey("traceId") == false)
                {
                    context.ProblemDetails.Extensions.Add("traceId", context.HttpContext.TraceIdentifier);
                }

                // Add timestamp
                if (context.ProblemDetails.Extensions.ContainsKey("timestamp") == false)
                {
                    context.ProblemDetails.Extensions.Add("timestamp", DateTime.UtcNow);
                }
            };
        });

        return services;
    }
}
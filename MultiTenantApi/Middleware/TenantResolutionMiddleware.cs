using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text.Json;
using Microsoft.Extensions.Options;
using MultiTenantApi.Configuration;
using MultiTenantApi.Models;
using MultiTenantApi.Services;

namespace MultiTenantApi.Middleware;

public class TenantResolutionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly TenantSettings _tenantSettings;
    private readonly ILogger<TenantResolutionMiddleware> _logger;
    private readonly IWebHostEnvironment _environment;

    public TenantResolutionMiddleware(
        RequestDelegate next, 
        IOptions<TenantSettings> tenantSettings,
        ILogger<TenantResolutionMiddleware> logger,
        IWebHostEnvironment environment)
    {
        _next = next;
        _tenantSettings = tenantSettings.Value;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context, ITenantService tenantService)
    {
        // Skip tenant resolution for Swagger endpoints
        if (IsSwaggerEndpoint(context))
        {
            await _next(context);
            return;
        }

        var tenantId = ResolveTenant(context);
        
        if (string.IsNullOrEmpty(tenantId))
        {
            if (_tenantSettings.RequireTenantHeader)
            {
                await WriteProblemDetailsAsync(context, ApiProblemDetails.Create(
                    type: ProblemTypes.TenantRequired,
                    title: ProblemTypes.GetTitle(ProblemTypes.TenantRequired),
                    status: 400,
                    detail: "Tenant identifier is required",
                    instance: context.Request.Path,
                    traceId: context.TraceIdentifier
                ));
                return;
            }
            
            tenantId = _tenantSettings.DefaultTenant;
        }

        if (!tenantService.IsValidTenant(tenantId))
        {
            await WriteProblemDetailsAsync(context, ApiProblemDetails.Create(
                type: ProblemTypes.TenantNotFound,
                title: ProblemTypes.GetTitle(ProblemTypes.TenantNotFound),
                status: 404,
                detail: $"Tenant '{tenantId}' not found",
                instance: context.Request.Path,
                traceId: context.TraceIdentifier
            ));
            return;
        }

        try
        {
            tenantService.SetTenant(tenantId);
            _logger.LogInformation("Request routed to tenant: {TenantId}", tenantId);
            
            await _next(context);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning("Unauthorized tenant access attempt: {Message}", ex.Message);
            await WriteProblemDetailsAsync(context, ApiProblemDetails.Create(
                type: ProblemTypes.Unauthorized,
                title: ProblemTypes.GetTitle(ProblemTypes.Unauthorized),
                status: 401,
                detail: "Unauthorized access",
                instance: context.Request.Path,
                traceId: context.TraceIdentifier
            ));
        }
    }

    private string? ResolveTenant(HttpContext context)
    {
        // Strategy 1: HTTP Header
        var tenantFromHeader = ResolveFromHeader(context);
        if (!string.IsNullOrEmpty(tenantFromHeader))
        {
            _logger.LogDebug("Tenant resolved from header: {TenantId}", tenantFromHeader);
            return tenantFromHeader;
        }

        // Strategy 2: JWT Claims
        var tenantFromJwt = ResolveFromJwtClaims(context);
        if (!string.IsNullOrEmpty(tenantFromJwt))
        {
            _logger.LogDebug("Tenant resolved from JWT: {TenantId}", tenantFromJwt);
            return tenantFromJwt;
        }

        // Strategy 3: Subdomain
        var tenantFromSubdomain = ResolveFromSubdomain(context);
        if (!string.IsNullOrEmpty(tenantFromSubdomain))
        {
            _logger.LogDebug("Tenant resolved from subdomain: {TenantId}", tenantFromSubdomain);
            return tenantFromSubdomain;
        }

        // Strategy 4: Query Parameter
        var tenantFromQuery = ResolveFromQueryParameter(context);
        if (!string.IsNullOrEmpty(tenantFromQuery))
        {
            _logger.LogDebug("Tenant resolved from query parameter: {TenantId}", tenantFromQuery);
            return tenantFromQuery;
        }

        _logger.LogDebug("No tenant identifier found in request");
        return null;
    }

    private string? ResolveFromHeader(HttpContext context)
    {
        return context.Request.Headers.TryGetValue(_tenantSettings.TenantHeaderName, out var headerValues)
            ? headerValues.FirstOrDefault()
            : null;
    }

    private string? ResolveFromJwtClaims(HttpContext context)
    {
        var authHeader = context.Request.Headers.Authorization.FirstOrDefault();
        if (string.IsNullOrEmpty(authHeader) || !authHeader.StartsWith("Bearer "))
            return null;

        try
        {
            var token = authHeader["Bearer ".Length..];
            var handler = new JwtSecurityTokenHandler();
            var jsonToken = handler.ReadJwtToken(token);
            
            return jsonToken.Claims?.FirstOrDefault(c => c.Type == "tenantId" || c.Type == "tenant")?.Value;
        }
        catch (Exception ex)
        {
            _logger.LogWarning("Failed to parse JWT token: {Message}", ex.Message);
            return null;
        }
    }

    private string? ResolveFromSubdomain(HttpContext context)
    {
        var host = context.Request.Host.Host;
        if (string.IsNullOrEmpty(host))
            return null;

        var parts = host.Split('.');
        if (parts.Length > 2)
        {
            // Extract subdomain (e.g., "tenant1" from "tenant1.myapp.com")
            return parts[0];
        }

        return null;
    }

    private string? ResolveFromQueryParameter(HttpContext context)
    {
        return context.Request.Query.TryGetValue("tenant", out var queryValues)
            ? queryValues.FirstOrDefault()
            : null;
    }

    private static bool IsSwaggerEndpoint(HttpContext context)
    {
        var path = context.Request.Path.Value?.ToLowerInvariant();
        return path != null && (
            path.StartsWith("/swagger") ||
            path.Contains("swagger") ||
            path.EndsWith("/swagger.json") ||
            path.EndsWith("/openapi.json") ||
            path.Contains("/swagger/") ||
            path == "/"  // Root path that redirects to swagger
        );
    }

    private static async Task WriteProblemDetailsAsync(HttpContext context, ApiProblemDetails problemDetails)
    {
        context.Response.StatusCode = problemDetails.Status ?? 500;
        context.Response.ContentType = "application/problem+json";

        var jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        var jsonResponse = JsonSerializer.Serialize(problemDetails, jsonOptions);
        await context.Response.WriteAsync(jsonResponse);
    }
}
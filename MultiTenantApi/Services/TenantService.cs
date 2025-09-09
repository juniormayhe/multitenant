using Microsoft.Extensions.Options;
using MultiTenantApi.Configuration;
using MultiTenantApi.Models;

namespace MultiTenantApi.Services;

public class TenantService : ITenantService
{
    private readonly TenantSettings _tenantSettings;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<TenantService> _logger;
    private string? _currentTenant;

    public TenantService(
        IOptions<TenantSettings> tenantSettings,
        IHttpContextAccessor httpContextAccessor,
        ILogger<TenantService> logger)
    {
        _tenantSettings = tenantSettings.Value;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public string? GetCurrentTenant()
    {
        return _currentTenant;
    }

    public TenantInfo? GetTenantInfo(string? tenantId)
    {
        if (string.IsNullOrEmpty(tenantId))
            return null;

        return _tenantSettings.Tenants.TryGetValue(tenantId, out var tenant) ? tenant : null;
    }

    public void SetTenant(string tenantId)
    {
        if (IsValidTenant(tenantId))
        {
            _currentTenant = tenantId;
            _logger.LogDebug("Tenant set to: {TenantId}", tenantId);
        }
        else
        {
            _logger.LogWarning("Invalid tenant attempted to be set: {TenantId}", tenantId);
            throw new UnauthorizedAccessException($"Invalid tenant: {tenantId}");
        }
    }

    public bool IsValidTenant(string? tenantId)
    {
        if (string.IsNullOrEmpty(tenantId))
            return false;

        return _tenantSettings.Tenants.ContainsKey(tenantId) && 
               _tenantSettings.Tenants[tenantId].IsActive;
    }
}
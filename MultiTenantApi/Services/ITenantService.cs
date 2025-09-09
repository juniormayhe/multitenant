using MultiTenantApi.Models;

namespace MultiTenantApi.Services;

public interface ITenantService
{
    string? GetCurrentTenant();
    TenantInfo? GetTenantInfo(string? tenantId);
    void SetTenant(string tenantId);
    bool IsValidTenant(string? tenantId);
}
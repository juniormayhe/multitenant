using MultiTenantApi.Models;

namespace MultiTenantApi.Configuration;

public class TenantSettings
{
    public const string SectionName = "TenantSettings";
    
    public Dictionary<string, TenantInfo> Tenants { get; set; } = new();
    public string DefaultTenant { get; set; } = string.Empty;
    public bool RequireTenantHeader { get; set; } = true;
    public string TenantHeaderName { get; set; } = "tenantId";
}
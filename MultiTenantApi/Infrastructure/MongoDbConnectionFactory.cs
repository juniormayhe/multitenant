using System.Collections.Concurrent;
using MongoDB.Driver;
using MultiTenantApi.Services;

namespace MultiTenantApi.Infrastructure;

public class MongoDbConnectionFactory : IMongoDbConnectionFactory
{
    private readonly ITenantService _tenantService;
    private readonly ILogger<MongoDbConnectionFactory> _logger;
    private readonly ConcurrentDictionary<string, IMongoClient> _clients = new();
    private readonly ConcurrentDictionary<string, IMongoDatabase> _databases = new();

    public MongoDbConnectionFactory(
        ITenantService tenantService,
        ILogger<MongoDbConnectionFactory> logger)
    {
        _tenantService = tenantService;
        _logger = logger;
    }

    public IMongoDatabase GetDatabase()
    {
        var currentTenant = _tenantService.GetCurrentTenant();
        if (string.IsNullOrEmpty(currentTenant))
        {
            throw new InvalidOperationException("No tenant context available");
        }

        return GetDatabase(currentTenant);
    }

    public IMongoDatabase GetDatabase(string tenantId)
    {
        var tenantInfo = _tenantService.GetTenantInfo(tenantId);
        if (tenantInfo == null)
        {
            throw new ArgumentException($"Tenant '{tenantId}' not found", nameof(tenantId));
        }

        var cacheKey = $"{tenantId}:{tenantInfo.DatabaseName}";
        
        return _databases.GetOrAdd(cacheKey, _ =>
        {
            var client = _clients.GetOrAdd(tenantId, _ =>
            {
                _logger.LogDebug("Creating new MongoDB client for tenant: {TenantId}", tenantId);
                return new MongoClient(tenantInfo.ConnectionString);
            });

            _logger.LogDebug("Creating database connection for tenant: {TenantId}, Database: {DatabaseName}", 
                tenantId, tenantInfo.DatabaseName);
            
            return client.GetDatabase(tenantInfo.DatabaseName);
        });
    }

    public IMongoCollection<T> GetCollection<T>(string collectionName)
    {
        var database = GetDatabase();
        return database.GetCollection<T>(collectionName);
    }

    public IMongoCollection<T> GetCollection<T>(string tenantId, string collectionName)
    {
        var database = GetDatabase(tenantId);
        return database.GetCollection<T>(collectionName);
    }
}
using MongoDB.Driver;

namespace MultiTenantApi.Infrastructure;

public interface IMongoDbConnectionFactory
{
    IMongoDatabase GetDatabase();
    IMongoDatabase GetDatabase(string tenantId);
    IMongoCollection<T> GetCollection<T>(string collectionName);
    IMongoCollection<T> GetCollection<T>(string tenantId, string collectionName);
}
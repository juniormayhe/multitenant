using System.Linq.Expressions;
using MongoDB.Bson;
using MongoDB.Driver;
using MultiTenantApi.Infrastructure;

namespace MultiTenantApi.Repositories;

public class MongoRepository<T> : IRepository<T> where T : class
{
    private readonly IMongoCollection<T> _collection;
    private readonly ILogger<MongoRepository<T>> _logger;
    
    public MongoRepository(
        IMongoDbConnectionFactory connectionFactory,
        ILogger<MongoRepository<T>> logger,
        string? collectionName = null)
    {
        _logger = logger;
        var actualCollectionName = collectionName ?? typeof(T).Name.ToLowerInvariant();
        _collection = connectionFactory.GetCollection<T>(actualCollectionName);
    }

    public async Task<T?> FindByIdAsync(string id)
    {
        try
        {
            var filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
        catch (FormatException)
        {
            var filter = Builders<T>.Filter.Eq("_id", id);
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding entity by ID: {Id}", id);
            throw;
        }
    }

    public async Task<T?> FindOneAsync(Expression<Func<T, bool>> filter)
    {
        try
        {
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding single entity with filter");
            throw;
        }
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>>? filter = null)
    {
        try
        {
            var query = filter != null ? _collection.Find(filter) : _collection.Find(_ => true);
            return await query.ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error finding entities with filter");
            throw;
        }
    }

    public async Task<IEnumerable<T>> ListAsync(int skip = 0, int limit = 100)
    {
        try
        {
            return await _collection.Find(_ => true)
                .Skip(skip)
                .Limit(limit)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error listing entities with pagination. Skip: {Skip}, Limit: {Limit}", skip, limit);
            throw;
        }
    }

    public async Task<T> InsertAsync(T entity)
    {
        try
        {
            await _collection.InsertOneAsync(entity);
            _logger.LogDebug("Entity inserted successfully");
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting entity");
            throw;
        }
    }

    public async Task<IEnumerable<T>> InsertManyAsync(IEnumerable<T> entities)
    {
        try
        {
            var entitiesList = entities.ToList();
            await _collection.InsertManyAsync(entitiesList);
            _logger.LogDebug("Inserted {Count} entities successfully", entitiesList.Count);
            return entitiesList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error inserting multiple entities");
            throw;
        }
    }

    public async Task<T> UpsertAsync(string id, T entity)
    {
        try
        {
            FilterDefinition<T> filter;
            try
            {
                filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            }
            catch (FormatException)
            {
                filter = Builders<T>.Filter.Eq("_id", id);
            }

            var options = new ReplaceOptions { IsUpsert = true };
            await _collection.ReplaceOneAsync(filter, entity, options);
            _logger.LogDebug("Entity upserted successfully with ID: {Id}", id);
            return entity;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error upserting entity with ID: {Id}", id);
            throw;
        }
    }

    public async Task<bool> UpdateAsync(string id, T entity)
    {
        try
        {
            FilterDefinition<T> filter;
            try
            {
                filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            }
            catch (FormatException)
            {
                filter = Builders<T>.Filter.Eq("_id", id);
            }

            var result = await _collection.ReplaceOneAsync(filter, entity);
            _logger.LogDebug("Entity update result - Matched: {Matched}, Modified: {Modified}", 
                result.MatchedCount, result.ModifiedCount);
            return result.ModifiedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating entity with ID: {Id}", id);
            throw;
        }
    }

    public async Task<bool> UpdateOneAsync(Expression<Func<T, bool>> filter, T entity)
    {
        try
        {
            var result = await _collection.ReplaceOneAsync(filter, entity);
            _logger.LogDebug("Entity update result - Matched: {Matched}, Modified: {Modified}", 
                result.MatchedCount, result.ModifiedCount);
            return result.ModifiedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating single entity with filter");
            throw;
        }
    }

    public async Task<long> UpdateManyAsync(Expression<Func<T, bool>> filter, object update)
    {
        try
        {
            var updateDefinition = new BsonDocumentUpdateDefinition<T>(update.ToBsonDocument());
            var result = await _collection.UpdateManyAsync(filter, updateDefinition);
            _logger.LogDebug("Bulk update result - Matched: {Matched}, Modified: {Modified}", 
                result.MatchedCount, result.ModifiedCount);
            return result.ModifiedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating multiple entities");
            throw;
        }
    }

    public async Task<bool> DeleteAsync(string id)
    {
        try
        {
            FilterDefinition<T> filter;
            try
            {
                filter = Builders<T>.Filter.Eq("_id", ObjectId.Parse(id));
            }
            catch (FormatException)
            {
                filter = Builders<T>.Filter.Eq("_id", id);
            }

            var result = await _collection.DeleteOneAsync(filter);
            _logger.LogDebug("Entity delete result - Deleted: {Deleted}", result.DeletedCount);
            return result.DeletedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting entity with ID: {Id}", id);
            throw;
        }
    }

    public async Task<bool> DeleteOneAsync(Expression<Func<T, bool>> filter)
    {
        try
        {
            var result = await _collection.DeleteOneAsync(filter);
            _logger.LogDebug("Entity delete result - Deleted: {Deleted}", result.DeletedCount);
            return result.DeletedCount > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting single entity with filter");
            throw;
        }
    }

    public async Task<long> DeleteManyAsync(Expression<Func<T, bool>> filter)
    {
        try
        {
            var result = await _collection.DeleteManyAsync(filter);
            _logger.LogDebug("Bulk delete result - Deleted: {Deleted}", result.DeletedCount);
            return result.DeletedCount;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting multiple entities");
            throw;
        }
    }

    public async Task<long> CountAsync(Expression<Func<T, bool>>? filter = null)
    {
        try
        {
            return filter != null 
                ? await _collection.CountDocumentsAsync(filter)
                : await _collection.CountDocumentsAsync(_ => true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error counting entities");
            throw;
        }
    }

    public async Task<bool> ExistsAsync(Expression<Func<T, bool>> filter)
    {
        try
        {
            var count = await _collection.CountDocumentsAsync(filter, new CountOptions { Limit = 1 });
            return count > 0;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking entity existence");
            throw;
        }
    }
}
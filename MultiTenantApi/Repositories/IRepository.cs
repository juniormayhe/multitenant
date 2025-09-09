using System.Linq.Expressions;

namespace MultiTenantApi.Repositories;

public interface IRepository<T> where T : class
{
    Task<T?> FindByIdAsync(string id);
    Task<T?> FindOneAsync(Expression<Func<T, bool>> filter);
    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>>? filter = null);
    Task<IEnumerable<T>> ListAsync(int skip = 0, int limit = 100);
    Task<T> InsertAsync(T entity);
    Task<IEnumerable<T>> InsertManyAsync(IEnumerable<T> entities);
    Task<T> UpsertAsync(string id, T entity);
    Task<bool> UpdateAsync(string id, T entity);
    Task<bool> UpdateOneAsync(Expression<Func<T, bool>> filter, T entity);
    Task<long> UpdateManyAsync(Expression<Func<T, bool>> filter, object update);
    Task<bool> DeleteAsync(string id);
    Task<bool> DeleteOneAsync(Expression<Func<T, bool>> filter);
    Task<long> DeleteManyAsync(Expression<Func<T, bool>> filter);
    Task<long> CountAsync(Expression<Func<T, bool>>? filter = null);
    Task<bool> ExistsAsync(Expression<Func<T, bool>> filter);
}
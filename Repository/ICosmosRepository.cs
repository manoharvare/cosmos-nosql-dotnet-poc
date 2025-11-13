namespace CosmosSample.Repository;  // 👈 Important namespace

using System.Linq.Expressions;

public interface ICosmosRepository<T> where T : class
{
    Task AddItemAsync(T item);
    Task<T?> GetItemAsync(string id, string partitionKey);
    Task<IEnumerable<T>> GetItemsAsync(Expression<Func<T, bool>>? predicate = null);
    Task UpdateItemAsync(string id, T item);
    Task DeleteItemAsync(string id, string partitionKey);
}

namespace CosmosSample.Repository;

using System.Linq.Expressions;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Cosmos.Linq;

public class CosmosRepository<T> : ICosmosRepository<T> where T : class
{
    private readonly CosmosClient _client;
    private readonly string _databaseName;
    private readonly string _containerName;
    private Container? _container;

    public CosmosRepository(CosmosClient client, string databaseName, string containerName)
    {
        _client = client;
        _databaseName = databaseName;
        _containerName = containerName;
    }

    private Container GetContainer() => _container ??= _client.GetContainer(_databaseName, _containerName);

    public async Task AddItemAsync(T item)
    {
        var container = GetContainer();
        await container.CreateItemAsync(item);
    }

    public async Task<T?> GetItemAsync(string id, string partitionKey)
    {
        var container = GetContainer();
        try
        {
            var response = await container.ReadItemAsync<T>(id, new PartitionKey(partitionKey));
            return response.Resource;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return null;
        }
    }

    public async Task<IEnumerable<T>> GetItemsAsync(Expression<Func<T, bool>>? predicate = null)
    {
        var container = GetContainer();
        IQueryable<T> query = container.GetItemLinqQueryable<T>();

        if (predicate != null)
        {
            query = query.Where(predicate);
        }

        var iterator = query.ToFeedIterator();
        var results = new List<T>();

        while (iterator.HasMoreResults)
        {
            var response = await iterator.ReadNextAsync();
            results.AddRange(response);
        }

        return results;
    }

    public async Task UpdateItemAsync(string id, T item)
    {
        var container = GetContainer();
        await container.UpsertItemAsync(item);
    }

    public async Task DeleteItemAsync(string id, string partitionKey)
    {
        var container = GetContainer();
        await container.DeleteItemAsync<T>(id, new PartitionKey(partitionKey));
    }
}

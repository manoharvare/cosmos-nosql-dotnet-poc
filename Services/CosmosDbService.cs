using Microsoft.Azure.Cosmos;
using CosmosSample.Repository;

public class CosmosDbService
{
    private readonly CosmosClient _client;
    private readonly string _databaseName = "SchoolDB";
    private Database? _database;

    public CosmosDbService(CosmosClient client)
    {
        _client = client;
    }

    public async Task InitializeAsync()
    {
        _database = await _client.CreateDatabaseIfNotExistsAsync(_databaseName);

        // Define containers and partition keys here
        await CreateContainerIfNotExistsAsync("Students", "/Department");
        await CreateContainerIfNotExistsAsync("Courses", "/Category");
    }

    private async Task CreateContainerIfNotExistsAsync(string containerName, string partitionKey)
    {
        if (_database == null)
            throw new InvalidOperationException("Database not initialized.");

        await _database.CreateContainerIfNotExistsAsync(new ContainerProperties
        {
            Id = containerName,
            PartitionKeyPath = partitionKey
        });
    }

    public ICosmosRepository<T> GetRepository<T>(string containerName)
        where T : class => new CosmosRepository<T>(_client, _databaseName, containerName);
}

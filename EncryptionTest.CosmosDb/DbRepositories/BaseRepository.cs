using EncryptionTest.Domain.Entities;
using Microsoft.Azure.Cosmos;

namespace SalariOS.Encryption.CosmosDb.DbRepositories;

public abstract class BaseRepository<T> where T : BaseEntity
{
    private readonly CosmosClient _cosmosClient;
    private Microsoft.Azure.Cosmos.Container? _container;
    private readonly SemaphoreSlim _initLock = new(1, 1);

    protected string ContainerName { get; }
    protected string DatabaseName { get; }

    public BaseRepository(CosmosClient cosmosClient, string databaseName, string containerName)
    {
        _cosmosClient = cosmosClient;
        DatabaseName = databaseName;
        ContainerName = containerName;
    }

    protected async Task<Microsoft.Azure.Cosmos.Container> GetContainerAsync()
    {
        await _initLock.WaitAsync();
        try
        {
            if (_container != null) return _container;

            // Create database (serverless - no throughput provisioning needed)
            var database = await _cosmosClient.CreateDatabaseIfNotExistsAsync(DatabaseName);

            // Create container with id as partition key
            var containerResponse = await database.Database.CreateContainerIfNotExistsAsync(
                ContainerName,
                "/id"); // id as partition key

            _container = containerResponse.Container;
            return _container;
        }
        finally
        {
            _initLock.Release();
        }
    }

    /// <summary>
    /// Deletes a database by name.
    /// </summary>
    /// <param name="databaseName">The name of the database to delete.</param>
    public async Task DeleteDatabaseAsync(string databaseName)
    {
        try
        {
            var database = _cosmosClient.GetDatabase(databaseName);
            await database.DeleteAsync();
            Console.WriteLine($"Database '{databaseName}' deleted successfully.");
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"Database '{databaseName}' not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting database '{databaseName}': {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// Deletes a container from a specific database.
    /// </summary>
    /// <param name="databaseName">The name of the database containing the container.</param>
    /// <param name="containerName">The name of the container to delete.</param>
    public async Task DeleteContainerAsync(string databaseName, string containerName)
    {
        try
        {
            var database = _cosmosClient.GetDatabase(databaseName);
            var container = database.GetContainer(containerName);
            await container.DeleteContainerAsync();
            Console.WriteLine($"Container '{containerName}' in database '{databaseName}' deleted successfully.");
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            Console.WriteLine($"Container '{containerName}' in database '{databaseName}' not found.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting container '{containerName}' in database '{databaseName}': {ex.Message}");
            throw;
        }
    }

    protected void InitiateNewEntity(T entity)
    {
        var id = typeof(T).GetProperty("Id");
        if (id != null && id.PropertyType == typeof(Guid))
        {
            var currentValue = (Guid)id.GetValue(entity)!;
            if (currentValue == Guid.Empty)
            {
                id.SetValue(entity, Guid.NewGuid());
            }
        }

        var isCurrent = typeof(T).GetProperty("IsCurrent");
        if (isCurrent != null && isCurrent.PropertyType == typeof(bool))
        {
            var currentValue = (bool)isCurrent.GetValue(entity)!;
            if (!currentValue)
            {
                isCurrent.SetValue(entity, true);
            }
        }

        var createdAt = typeof(T).GetProperty("CreatedAt");
        if (createdAt != null && createdAt.PropertyType == typeof(DateTime))
        {
            var currentValue = (DateTime)createdAt.GetValue(entity)!;
            if (currentValue == default)
            {
                createdAt.SetValue(entity, DateTime.UtcNow);
            }
        }
    }
}
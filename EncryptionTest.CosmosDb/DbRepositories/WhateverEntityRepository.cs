
using EncryptionTest.CosmosDb.DbMappers;
using EncryptionTest.CosmosDb.DbModels;
using EncryptionTest.Domain.Entities;
using EncryptionTest.Domain.Interfaces;
using Microsoft.Azure.Cosmos;
using SalariOS.Encryption.CosmosDb.DbRepositories;

namespace EncryptionTest.CosmosDb.DbRepositories;

public class WhateverEntityRepository : BaseRepository<WhateverEntity>, IWhateverEntityRepository
{
    public WhateverEntityRepository(CosmosClient cosmosClient, string databaseName, string containerName)
        : base(cosmosClient, databaseName, containerName)
    {
    }

    public async Task<WhateverEntity?> InsertWhateverEntityAsync(WhateverEntity whateverEntity)
    {
        var container = await GetContainerAsync();

        try
        {
            InitiateNewEntity(whateverEntity);

            // Convert JsonElement to WhateverEntity domain entity
            var model = WhateverEntityDbMapper.ToCosmosDbModel(whateverEntity);

            // Upload to Cosmos DB
            var whateverEntityDb = await container.CreateItemAsync(model, new PartitionKey(model.Id.ToString()));
            WhateverEntity result = WhateverEntityDbMapper.ToDomainEntity(whateverEntityDb.Resource);
            return result;
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.Conflict)
        {
            // Item already exists, skip it
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error uploading whatever entity: {ex.Message}");
            return null;
        }
    }

    public async Task<List<WhateverEntity>> GetAllWhateverEntitiesAsync()
    {
        var container = await GetContainerAsync();

        try
        {
            var query = "SELECT * FROM c";
            var queryDefinition = new QueryDefinition(query);
            var queryResultSetIterator = container.GetItemQueryIterator<WhateverEntityDbModel>(queryDefinition);

            List<WhateverEntity> whateverEntities = new List<WhateverEntity>();

            while (queryResultSetIterator.HasMoreResults)
            {
                var currentResultSet = await queryResultSetIterator.ReadNextAsync();
                foreach (var whateverEntityDbModel in currentResultSet)
                {
                    WhateverEntity whateverEntity = WhateverEntityDbMapper.ToDomainEntity(whateverEntityDbModel);
                    whateverEntities.Add(whateverEntity);
                }
            }

            return whateverEntities;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving whatever entities: {ex.Message}");
            return new List<WhateverEntity>();
        }
    }

    public async Task<WhateverEntity?> GetWhateverEntityByIdAsync(Guid id)
    {
        var container = await GetContainerAsync();

        try
        {
            var query = $"SELECT * FROM c WHERE c.id = @id";
            var queryDefinition = new QueryDefinition(query).WithParameter("@id", id.ToString());
            var queryResultSetIterator = container.GetItemQueryIterator<WhateverEntityDbModel>(queryDefinition);

            WhateverEntity? whateverEntity = null;

            while (queryResultSetIterator.HasMoreResults)
            {
                var currentResultSet = await queryResultSetIterator.ReadNextAsync();
                foreach (var whateverEntityDbModel in currentResultSet)
                {
                    whateverEntity = WhateverEntityDbMapper.ToDomainEntity(whateverEntityDbModel);
                    break;
                }
            }

            return whateverEntity;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error retrieving whatever entities: {ex.Message}");
            return null;
        }
    }

    public async Task<WhateverEntity> UpdateWhateverEntityAsync(WhateverEntity whateverEntity)
    {
        var container = await GetContainerAsync();

        try
        {
            var model = WhateverEntityDbMapper.ToCosmosDbModel(whateverEntity);
            var response = await container.ReplaceItemAsync(model, model.Id.ToString(), new PartitionKey(model.Id.ToString()));
            return WhateverEntityDbMapper.ToDomainEntity(response.Resource);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating whatever entity: {ex.Message}");
            throw;
        }
    }

    public async Task<WhateverEntity?> DeleteWhateverEntityAsync(Guid whateverId)
    {
        var container = await GetContainerAsync();

        try
        {
            var id = whateverId.ToString();
            // Read the item first before deleting to return it
            var response = await container.ReadItemAsync<WhateverEntityDbModel>(id, new PartitionKey(id));
            var whateverEntityToDelete = response.Resource;
            
            // Now delete the item
            await container.DeleteItemAsync<WhateverEntityDbModel>(id, new PartitionKey(id));
            
            // Return the whatever entity that was deleted
            return WhateverEntityDbMapper.ToDomainEntity(whateverEntityToDelete);
        }
        catch (CosmosException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            // Item doesn't exist, consider it already deleted
            Console.WriteLine($"Whatever entity {whateverId} not found, may already be deleted.");
            return null;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error deleting whatever entity: {ex.Message}");
            throw;
        }
    }
}

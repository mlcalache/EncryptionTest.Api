using EncryptionTest.CosmosDb.DbRepositories;
using EncryptionTest.Domain.Interfaces;
using Microsoft.Azure.Cosmos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EncryptionTest.CosmosDB;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCosmosDbRepositories(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Register CosmosClient as singleton with optimized settings
        var cosmosEndpoint = configuration["CosmosDb:AccountEndpoint"] 
            ?? throw new InvalidOperationException("CosmosDb:AccountEndpoint not configured");
        var cosmosKey = configuration["CosmosDb:AccountKey"] 
            ?? throw new InvalidOperationException("CosmosDb:AccountKey not configured");
        
        services.AddSingleton<CosmosClient>(sp =>
        {
            var clientOptions = new CosmosClientOptions
            {
                ConnectionMode = ConnectionMode.Direct,
                MaxRetryAttemptsOnRateLimitedRequests = 9,
                MaxRetryWaitTimeOnRateLimitedRequests = TimeSpan.FromSeconds(30),
                SerializerOptions = new CosmosSerializationOptions
                {
                    PropertyNamingPolicy = CosmosPropertyNamingPolicy.CamelCase
                }
            };
            return new CosmosClient(cosmosEndpoint, cosmosKey, clientOptions);
        });
        
        // Register repositories with factory pattern to provide required parameters
        var databaseName = configuration["CosmosDb:DatabaseName"] ?? "salarios";
        var whateverEntitiesContainerName = configuration["CosmosDb:WhateverEntitiesContainerName"] ?? "whateverentities";
        
        services.AddScoped<IWhateverEntityRepository>(sp => 
            new WhateverEntityRepository(
                sp.GetRequiredService<CosmosClient>(),
                databaseName,
                whateverEntitiesContainerName));
                
        return services;
    }
}

using System.Net.Http.Headers;
using EncryptionTest.Domain.Entities;
using EncryptionTest.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;
using TestEncryption.Api.Services;

namespace TestEncryption.Api;

public static class WhateverEntityEndpoints
{
    public static void MapWhateverEntityEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/whatever-entities")
            .WithTags("WhateverEntities")
            .RequireAuthorization();

        group.MapPost("/", async (
            [FromBody] CreateWhateverEntityRequest request,
            IWhateverEntityRepository repository,
            IEncryptionService encryptionService,
            IUserContextService userContext) =>
        {
            var userKey = userContext.GetUserKey();
            
            var entity = new WhateverEntity
            {
                Id = Guid.NewGuid(),
                Name = encryptionService.Encrypt(request.Name, userKey),
                Value = encryptionService.Encrypt(request.Value.ToString(), userKey)
            };

            var result = await repository.InsertWhateverEntityAsync(entity);
            
            if (result == null)
            {
                return Results.Conflict(new { message = "Entity already exists" });
            }

            return Results.Created($"/api/whatever-entities/{result.Id}", result);
        })
        .WithName("CreateWhateverEntity")
        .RequireAuthorization();

        group.MapGet("/", async (
            IWhateverEntityRepository repository,
            IEncryptionService encryptionService,
            IUserContextService userContext) =>
        {
            var userKey = userContext.GetUserKey();
            var entities = await repository.GetAllWhateverEntitiesAsync();
            
            // Decrypt each entity's name
            foreach (var entity in entities)
            {
                try
                {
                    if (!string.IsNullOrEmpty(entity.Name))
                    {
                        entity.Name = encryptionService.Decrypt(entity.Name, userKey);
                        entity.Value = encryptionService.Decrypt(entity.Value, userKey);
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    entity.Name = string.Empty;
                }
            }

            return Results.Ok(entities);
        })
        .WithName("GetAllWhateverEntities")
        .RequireAuthorization();

        group.MapGet("/{id:guid}", async (
            Guid id,
            IWhateverEntityRepository repository,
            IEncryptionService encryptionService,
            IUserContextService userContext) =>
        {
            var entity = await repository.GetWhateverEntityByIdAsync(id);
            
            if (entity == null)
            {
                return Results.NotFound(new { message = $"Entity with id {id} not found" });
            }

            var userKey = userContext.GetUserKey();
            try
            {
                entity.Name = encryptionService.Decrypt(entity.Name, userKey);
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Forbid();
            }

            return Results.Ok(entity);
        })
        .WithName("GetWhateverEntityById")
        .RequireAuthorization();

        group.MapPut("/{id:guid}", async (
            Guid id,
            [FromBody] UpdateWhateverEntityRequest request,
            IWhateverEntityRepository repository,
            IEncryptionService encryptionService,
            IUserContextService userContext) =>
        {
            var existingEntity = await repository.GetWhateverEntityByIdAsync(id);
            
            if (existingEntity == null)
            {
                return Results.NotFound(new { message = $"Entity with id {id} not found" });
            }

            var userKey = userContext.GetUserKey();
            
            // Verify user can decrypt (owns this entity)
            try
            {
                encryptionService.Decrypt(existingEntity.Name, userKey);
            }
            catch (UnauthorizedAccessException)
            {
                return Results.Forbid();
            }

            existingEntity.Name = encryptionService.Encrypt(request.Name, userKey);
            existingEntity.Value = encryptionService.Encrypt(request.Value.ToString(), userKey);

            var updated = await repository.UpdateWhateverEntityAsync(existingEntity);
            return Results.Ok(updated);
        })
        .WithName("UpdateWhateverEntity")
        .RequireAuthorization();

        group.MapDelete("/{id:guid}", async (
            Guid id,
            IWhateverEntityRepository repository) =>
        {
            var deleted = await repository.DeleteWhateverEntityAsync(id);
            
            if (deleted == null)
            {
                return Results.NotFound(new { message = $"Entity with id {id} not found" });
            }

            return Results.Ok(deleted);
        })
        .WithName("DeleteWhateverEntity")
        .RequireAuthorization();
    }
}

public record CreateWhateverEntityRequest(string Name, int Value);
public record UpdateWhateverEntityRequest(string Name, int Value);

using System.Text.Json.Serialization;

namespace EncryptionTest.CosmosDb.DbModels;

public class WhateverEntityDbModel
{
    [JsonPropertyName("id")]
    public required Guid Id { get; set; }

    [JsonPropertyName("type")]
    public required string Name { get; set; }

    [JsonPropertyName("value")]
    public required string Value { get; set; }
}
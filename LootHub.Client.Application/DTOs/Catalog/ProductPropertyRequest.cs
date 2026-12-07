namespace LootHub.Client.Application.DTOs.Catalog;

public sealed record ProductPropertyRequest(
    Guid PropertyId, 
    string Value
    );

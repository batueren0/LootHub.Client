namespace LootHub.Client.Application.DTOs.Catalog;

public sealed record ProductPropertyResponse(
    Guid PropertyId,
    string Name,
    string Value
    );

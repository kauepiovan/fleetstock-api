namespace FleetStock.Api.DTOs;

public record ProductResponse(
    Guid Id,
    string Sku,
    string Name,
    string Category,
    int MinimumStock,
    int CurrentStock,
    bool IsActive,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt);
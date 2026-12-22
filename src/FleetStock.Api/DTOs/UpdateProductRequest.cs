namespace FleetStock.Api.DTOs;

public record UpdateProductRequest(string Sku, string Name, string Category, int MinimumStock);
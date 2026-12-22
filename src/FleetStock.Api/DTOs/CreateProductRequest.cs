namespace FleetStock.Api.DTOs;

public record CreateProductRequest(string Sku, string Name, string Category, int MinimumStock, int InitialStock);
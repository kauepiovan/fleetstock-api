using FleetStock.Api.Domain.Entities;

namespace FleetStock.Api.Repositories;

public interface IProductRepository
{ 
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);
    Task<bool> ExistsAsync(string sku, CancellationToken cancellationToken = default);
}
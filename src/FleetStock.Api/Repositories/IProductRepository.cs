using FleetStock.Api.Domain.Entities;

namespace FleetStock.Api.Repositories;

public interface IProductRepository
{
    Task CreateAsync(Product product, CancellationToken cancellationToken = default);

    Task<bool> ExistsAsync(string sku, CancellationToken cancellationToken = default);

    Task<(IReadOnlyCollection<Product> Items, int TotalCount)> GetPagedAsync(
        string? search,
        string? category,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<Product?> GetByIdForUpdateAsync(Guid id, CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
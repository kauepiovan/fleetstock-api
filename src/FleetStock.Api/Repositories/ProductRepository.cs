using FleetStock.Api.Domain.Entities;
using FleetStock.Api.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FleetStock.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext) => _dbContext = dbContext;

    public async Task CreateAsync(Product product, CancellationToken cancellationToken = default)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> ExistsAsync(string sku, CancellationToken cancellationToken = default) => 
        await _dbContext.Products.AnyAsync(p => p.Sku == sku, cancellationToken);
    
}
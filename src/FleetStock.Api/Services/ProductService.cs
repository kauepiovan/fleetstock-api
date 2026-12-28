using FleetStock.Api.Domain.Entities;
using FleetStock.Api.DTOs;
using FleetStock.Api.Repositories;

namespace FleetStock.Api.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductResponse?> CreateAsync(CreateProductRequest createProductRequest,
        CancellationToken cancellationToken = default)
    {
        var exist = await _productRepository.ExistsAsync(
            createProductRequest.Sku.ToUpperInvariant(),
            cancellationToken);

        if (exist) return null;

        var entity = new Product(
            createProductRequest.Sku,
            createProductRequest.Name,
            createProductRequest.Category,
            createProductRequest.MinimumStock,
            createProductRequest.InitialStock
        );

        await _productRepository.CreateAsync(entity, cancellationToken);

        return MapProductToResponse(entity);
    }

    public Task<PagedResponse<ProductResponse>> GetAllAsync(int page, int pageSize, string? search = null, string? category = null,
        CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest updateProductRequest, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private static ProductResponse MapProductToResponse(Product product) => new ProductResponse(
        product.Id,
        product.Sku,
        product.Name,
        product.Category,
        product.MinimumStock,
        product.CurrentStock,
        product.IsActive,
        product.CreatedAt,
        product.UpdatedAt);
}
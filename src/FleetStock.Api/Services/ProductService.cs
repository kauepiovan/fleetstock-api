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

    public async Task<PagedResponse<ProductResponse>> GetAllAsync(
        string? search,
        string? category,
        int page = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        page = page <= 0 ? 1 : page;
        pageSize = Math.Clamp(pageSize, 1, 100);

        var (items, totalCount) = await _productRepository.GetPagedAsync(
            search,
            category,
            page,
            pageSize,
            cancellationToken);

        return new PagedResponse<ProductResponse>()
        {
            Items = items.Select(MapProductToResponse).ToList(),
            TotalCount = totalCount,
            PageSize = pageSize,
            Page = page
        };
    }

    public async Task<ProductResponse?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _productRepository.GetByIdAsync(id, cancellationToken);

        return result is null ? null : MapProductToResponse(result);
    }

    public Task<ProductResponse?> UpdateAsync(Guid id, UpdateProductRequest updateProductRequest,
        CancellationToken cancellationToken = default)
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
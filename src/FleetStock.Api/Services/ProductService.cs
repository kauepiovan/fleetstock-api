using FleetStock.Api.Domain.Entities;
using FleetStock.Api.Domain.Exceptions;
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

    public async Task<ProductResponse> CreateAsync(CreateProductRequest createProductRequest,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = createProductRequest.Sku.ToUpperInvariant();

        var exists = await _productRepository.ExistsAsync(normalizedSku, cancellationToken);

        if (exists)
            throw new DuplicateSkuException(normalizedSku);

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

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var result = await _productRepository.GetByIdAsync(id, cancellationToken);

        if (result is null)
            throw new NotFoundException(nameof(Product), id);

        return MapProductToResponse(result);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest updateProductRequest,
        CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdForWriteAsync(id, cancellationToken);

        if (product is null)
            throw new NotFoundException(nameof(Product), id);

        var (sku, name, category, minimumStock) = updateProductRequest;
        var normalizedSku = sku.ToUpperInvariant();

        var skuChanged = !string.Equals(product.Sku, normalizedSku, StringComparison.Ordinal);

        if (skuChanged && await _productRepository.ExistsAsync(normalizedSku, cancellationToken))
            throw new DuplicateSkuException(normalizedSku);

        product.UpdateProduct(normalizedSku, name, category, minimumStock);

        await _productRepository.SaveChangesAsync(cancellationToken);

        return MapProductToResponse(product);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await _productRepository.GetByIdForWriteAsync(id, cancellationToken);
        
        if (product is null)
            return false;
        
        product.Deactivate();

        await _productRepository.SaveChangesAsync(cancellationToken);
        
        return true;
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
using FleetStock.Api.DTOs;

namespace FleetStock.Api.Services;

public interface IProductService
{
    Task<ProductResponse?> CreateAsync(
        CreateProductRequest createProductRequest,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<ProductResponse>> GetAllAsync(
        int page,
        int pageSize,
        string? search = null,
        string? category = null,
        CancellationToken cancellationToken = default);

    Task<ProductResponse?> GetByIdAsync(
        Guid id, 
        CancellationToken cancellationToken = default);
    
    Task<ProductResponse?> UpdateAsync(
        Guid id, 
        UpdateProductRequest updateProductRequest,
        CancellationToken cancellationToken = default);
    
    Task<bool> DeleteAsync(
        Guid id,  
        CancellationToken cancellationToken = default);
}
using FleetStock.Api.DTOs;

namespace FleetStock.Api.Services;

public interface IProductService
{
    Task<ProductResponse?> CreateAsync(
        CreateProductRequest createProductRequest,
        CancellationToken cancellationToken = default);

    Task<PagedResponse<ProductResponse>> GetAllAsync(
        string? search,
        string? category,
        int page = 1,
        int pageSize = 10,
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
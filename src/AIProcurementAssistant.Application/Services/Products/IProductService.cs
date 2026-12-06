using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.Products;

namespace AIProcurementAssistant.Application.Services.Products;

/// <summary>
/// Product use cases.
/// Ürün senaryoları.
/// </summary>
public interface IProductService
{
    /// <summary>
    /// Gets all products.
    /// Bütün ürünleri getirir.
    /// </summary>
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products at or below minimum stock.
    /// Stoğu minimum seviyede veya altında olan ürünleri getirir.
    /// </summary>
    Task<IReadOnlyList<ProductDto>> GetCriticalAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a product by id.
    /// Id ile ürün getirir.
    /// </summary>
    Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new product.
    /// Yeni ürün oluşturur.
    /// </summary>
    Task<Result<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a product.
    /// Ürünü günceller.
    /// </summary>
    Task<Result> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a product.
    /// Ürünü soft delete ile siler.
    /// </summary>
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
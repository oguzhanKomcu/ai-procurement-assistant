using AIProcurementAssistant.Domain.Entities;

namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Data access for products.
/// Ürünler için veri erişimi.
/// </summary>
public interface IProductRepository : IRepository<Product>
{
    /// <summary>
    /// Gets all products with their categories.
    /// Bütün ürünleri kategorileriyle birlikte getirir.
    /// </summary>
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets products at or below minimum stock.
    /// Stoğu minimum seviyede veya altında olan ürünleri getirir.
    /// </summary>
    Task<IReadOnlyList<Product>> GetCriticalAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a product with this SKU exists.
    /// Bu SKU'ya sahip bir ürün var mı kontrol eder.
    /// </summary>
    Task<bool> SkuExistsAsync(string sku, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether any product belongs to the category.
    /// Kategoriye ait ürün var mı kontrol eder.
    /// </summary>
    Task<bool> AnyInCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
}
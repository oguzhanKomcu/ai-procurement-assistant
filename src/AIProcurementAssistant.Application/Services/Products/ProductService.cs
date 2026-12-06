using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.Products;
using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Entities;

namespace AIProcurementAssistant.Application.Services.Products;

/// <summary>
/// Handles product use cases.
/// Ürün senaryolarını yönetir.
/// </summary>
public class ProductService : IProductService
{
    private readonly IProductRepository _products;
    private readonly ICategoryRepository _categories;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Dependencies are injected by DI.
    /// Bağımlılıklar DI tarafından verilir.
    /// </summary>
    public ProductService(IProductRepository products, ICategoryRepository categories, IUnitOfWork unitOfWork)
    {
        _products = products;
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Gets all products with category names.
    /// Bütün ürünleri kategori adlarıyla getirir.
    /// </summary>
    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _products.GetAllAsync(cancellationToken);
        return products.Select(p => ToDto(p, p.Category.Name)).ToList();
    }

    /// <summary>
    /// Gets products at or below minimum stock.
    /// Stoğu minimum seviyede veya altında olan ürünleri getirir.
    /// </summary>
    public async Task<IReadOnlyList<ProductDto>> GetCriticalAsync(CancellationToken cancellationToken = default)
    {
        var products = await _products.GetCriticalAsync(cancellationToken);
        return products.Select(p => ToDto(p, p.Category.Name)).ToList();
    }

    /// <summary>
    /// Gets a product by id. Fails if not found.
    /// Id ile ürün getirir. Bulamazsa başarısız olur.
    /// </summary>
    public async Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result<ProductDto>.Failure("Product not found.");
        }

        return Result<ProductDto>.Success(ToDto(product, product.Category.Name));
    }

    /// <summary>
    /// Creates a new product. Fails if SKU exists or category is missing.
    /// Yeni ürün oluşturur. SKU varsa veya kategori yoksa başarısız olur.
    /// </summary>
    public async Task<Result<ProductDto>> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        // Cross-record rule: needs the database. / Başka kayıtlara bakan kural: veritabanı gerekir.
        if (await _products.SkuExistsAsync(request.Sku, cancellationToken))
        {
            return Result<ProductDto>.Failure($"SKU '{request.Sku}' already exists.");
        }

        // Category must exist; its name is needed for the DTO. / Kategori var olmalı; adı DTO için lazım.
        var category = await _categories.GetByIdAsync(request.CategoryId, cancellationToken);
        if (category is null)
        {
            return Result<ProductDto>.Failure("Category not found.");
        }

        try
        {
            var product = new Product(request.Name, request.Sku, request.UnitPrice,
                request.MinimumStock, request.CategoryId);

            await _products.AddAsync(product, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<ProductDto>.Success(ToDto(product, category.Name));
        }
        catch (DomainException ex)
        {
            // Translate domain errors to Result. / Domain hatasını Result'a çevir.
            return Result<ProductDto>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Updates a product. Fails if product or category is missing.
    /// Ürünü günceller. Ürün veya kategori yoksa başarısız olur.
    /// </summary>
    public async Task<Result> UpdateAsync(int id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Product not found.");
        }

        // Only existence matters here. / Burada sadece var olup olmadığı önemli.
        if (!await _categories.ExistsAsync(request.CategoryId, cancellationToken))
        {
            return Result.Failure("Category not found.");
        }

        try
        {
            product.UpdateDetails(request.Name, request.UnitPrice, request.MinimumStock, request.CategoryId);

            // No Update() call: EF Core tracks the change. / Update() yok: EF Core değişikliği takip eder.
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Soft deletes a product. Fails if not found.
    /// Ürünü soft delete ile siler. Bulamazsa başarısız olur.
    /// </summary>
    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _products.GetByIdAsync(id, cancellationToken);
        if (product is null)
        {
            return Result.Failure("Product not found.");
        }

        product.SoftDelete();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Maps a product entity to a DTO.
    /// Ürün entity'sini DTO'ya çevirir.
    /// </summary>
    private static ProductDto ToDto(Product p, string categoryName) => new(
        p.Id, p.Name, p.Sku, p.UnitPrice, p.CurrentStock,
        p.MinimumStock, p.IsCritical, p.CategoryId, categoryName);
}
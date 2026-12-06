using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.Categories;

namespace AIProcurementAssistant.Application.Services.Categories;

/// <summary>
/// Category use cases.
/// Kategori senaryoları.
/// </summary>
public interface ICategoryService
{
    /// <summary>
    /// Gets all categories.
    /// Bütün kategorileri getirir.
    /// </summary>
    Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a category by id.
    /// Id ile kategori getirir.
    /// </summary>
    Task<Result<CategoryDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a new category.
    /// Yeni kategori oluşturur.
    /// </summary>
    Task<Result<CategoryDto>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates a category.
    /// Kategoriyi günceller.
    /// </summary>
    Task<Result> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft deletes a category.
    /// Kategoriyi soft delete ile siler.
    /// </summary>
    Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
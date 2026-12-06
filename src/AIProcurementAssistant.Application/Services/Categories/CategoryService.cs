using AIProcurementAssistant.Application.Abstractions.Persistence;
using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.Categories;
using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Entities;

namespace AIProcurementAssistant.Application.Services.Categories;

/// <summary>
/// Handles category use cases.
/// Kategori senaryolarını yönetir.
/// </summary>
public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categories;
    private readonly IProductRepository _products;
    private readonly IUnitOfWork _unitOfWork;

    /// <summary>
    /// Dependencies are injected by DI.
    /// Bağımlılıklar DI tarafından verilir.
    /// </summary>
    public CategoryService(ICategoryRepository categories, IProductRepository products, IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _products = products;
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// Gets all categories.
    /// Bütün kategorileri getirir.
    /// </summary>
    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _categories.GetAllAsync(cancellationToken);
        return categories.Select(ToDto).ToList();
    }

    /// <summary>
    /// Gets a category by id. Fails if not found.
    /// Id ile kategori getirir. Bulamazsa başarısız olur.
    /// </summary>
    public async Task<Result<CategoryDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return Result<CategoryDto>.Failure("Category not found.");
        }

        return Result<CategoryDto>.Success(ToDto(category));
    }

    /// <summary>
    /// Creates a new category. Fails if the name is taken.
    /// Yeni kategori oluşturur. Ad kullanılıyorsa başarısız olur.
    /// </summary>
    public async Task<Result<CategoryDto>> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        if (await _categories.NameExistsAsync(request.Name, cancellationToken: cancellationToken))
        {
            return Result<CategoryDto>.Failure($"Category '{request.Name}' already exists.");
        }

        try
        {
            var category = new Category(request.Name, request.Description);

            await _categories.AddAsync(category, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result<CategoryDto>.Success(ToDto(category));
        }
        catch (DomainException ex)
        {
            // Translate domain errors to Result. / Domain hatasını Result'a çevir.
            return Result<CategoryDto>.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Updates a category. Fails if not found or the name is taken by another category.
    /// Kategoriyi günceller. Bulunamazsa veya ad başka kategoride kullanılıyorsa başarısız olur.
    /// </summary>
    public async Task<Result> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return Result.Failure("Category not found.");
        }

        // Exclude itself, or it collides with its own name. / Kendini hariç tut, yoksa kendi adıyla çakışır.
        if (await _categories.NameExistsAsync(request.Name, excludeId: id, cancellationToken))
        {
            return Result.Failure($"Category '{request.Name}' already exists.");
        }

        try
        {
            category.Update(request.Name, request.Description);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return Result.Success();
        }
        catch (DomainException ex)
        {
            return Result.Failure(ex.Message);
        }
    }

    /// <summary>
    /// Soft deletes a category. Fails if not found or it has products.
    /// Kategoriyi soft delete ile siler. Bulunamazsa veya ürünü varsa başarısız olur.
    /// </summary>
    public async Task<Result> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken);
        if (category is null)
        {
            return Result.Failure("Category not found.");
        }

        // Cross-record rule: checks the Products table. / Başka kayıtlara bakan kural: Products tablosuna bakar.
        if (await _products.AnyInCategoryAsync(id, cancellationToken))
        {
            return Result.Failure("Category has products and cannot be deleted.");
        }

        category.SoftDelete();
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success();
    }

    /// <summary>
    /// Maps a category entity to a DTO.
    /// Kategori entity'sini DTO'ya çevirir.
    /// </summary>
    private static CategoryDto ToDto(Category c) => new(c.Id, c.Name, c.Description);
}
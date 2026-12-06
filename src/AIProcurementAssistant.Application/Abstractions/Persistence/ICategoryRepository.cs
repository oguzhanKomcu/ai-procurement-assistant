using AIProcurementAssistant.Domain.Entities;

namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Data access for categories.
/// Kategoriler için veri erişimi.
/// </summary>
public interface ICategoryRepository : IRepository<Category>
{
    /// <summary>
    /// Gets all categories ordered by name.
    /// Bütün kategorileri ada göre sıralı getirir.
    /// </summary>
    Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether a category name is taken. Pass excludeId to ignore one category (for updates).
    /// Kategori adı kullanılıyor mu kontrol eder. Güncellemede excludeId ile bir kategori hariç tutulur.
    /// </summary>
    Task<bool> NameExistsAsync(string name, int? excludeId = null, CancellationToken cancellationToken = default);
}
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
}
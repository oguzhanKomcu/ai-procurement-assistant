using AIProcurementAssistant.Domain.Common;

namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Common data access for aggregate roots.
/// Aggregate root'lar için ortak veri erişimi.
/// </summary>
/// <typeparam name="T">
/// Entity type. Must derive from BaseEntity.
/// Entity tipi. BaseEntity'den türemeli.
/// </typeparam>
public interface IRepository<T> where T : BaseEntity
{
    /// <summary>
    /// Finds an entity by id. Returns null if not found.
    /// Id ile entity bulur. Bulamazsa null döner.
    /// </summary>
    Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether an entity with this id exists.
    /// Bu Id'ye sahip bir entity var mı kontrol eder.
    /// </summary>
    Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an entity to be added. Does not save; call IUnitOfWork.SaveChangesAsync.
    /// Entity'yi eklenecek olarak işaretler. Kaydetmez; IUnitOfWork.SaveChangesAsync çağrılmalı.
    /// </summary>
    Task AddAsync(T entity, CancellationToken cancellationToken = default);
}
namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Saves all pending changes as one transaction.
/// Bekleyen bütün değişiklikleri tek transaction olarak kaydeder.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Saves all changes. Returns the number of affected rows.
    /// Bütün değişiklikleri kaydeder. Etkilenen satır sayısını döner.
    /// </summary>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
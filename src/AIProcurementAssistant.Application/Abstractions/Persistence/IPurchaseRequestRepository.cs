using AIProcurementAssistant.Domain.Entities;

namespace AIProcurementAssistant.Application.Abstractions.Persistence;

/// <summary>
/// Data access for purchase requests.
/// Satın alma talepleri için veri erişimi.
/// </summary>
public interface IPurchaseRequestRepository : IRepository<PurchaseRequest>
{
    /// <summary>
    /// Gets requests created by the user, newest first.
    /// Kullanıcının oluşturduğu talepleri en yeniden başlayarak getirir.
    /// </summary>
    Task<IReadOnlyList<PurchaseRequest>> GetByRequesterAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets requests waiting for approval (Submitted), oldest first.
    /// Onay bekleyen (Submitted) talepleri en eskiden başlayarak getirir.
    /// </summary>
    Task<IReadOnlyList<PurchaseRequest>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Checks whether the product already has an open (not received, not rejected) replenishment request.
    /// Ürün için açık (teslim alınmamış, reddedilmemiş) bir stok yenileme talebi var mı kontrol eder.
    /// </summary>
    Task<bool> HasOpenReplenishmentAsync(int productId, CancellationToken cancellationToken = default);
}
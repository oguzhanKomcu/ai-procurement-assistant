using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.PurchaseRequests;

namespace AIProcurementAssistant.Application.Services.PurchaseRequests;

/// <summary>
/// Purchase request use cases and approval workflow.
/// Satın alma talebi senaryoları ve onay akışı.
/// </summary>
public interface IPurchaseRequestService
{
    /// <summary>
    /// Gets the user's own requests.
    /// Kullanıcının kendi taleplerini getirir.
    /// </summary>
    Task<IReadOnlyList<PurchaseRequestSummaryDto>> GetMyRequestsAsync(string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets requests waiting for approval.
    /// Onay bekleyen talepleri getirir.
    /// </summary>
    Task<IReadOnlyList<PurchaseRequestSummaryDto>> GetPendingAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a request with its lines.
    /// Talebi satırlarıyla birlikte getirir.
    /// </summary>
    Task<Result<PurchaseRequestDto>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates a draft request. Returns the new id.
    /// Taslak talep oluşturur. Yeni Id'yi döner.
    /// </summary>
    Task<Result<int>> CreateAsync(CreatePurchaseRequestRequest request, string userId, bool createdByAgent = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a line. Price is taken from the product.
    /// Satır ekler. Fiyat üründen alınır.
    /// </summary>
    Task<Result> AddItemAsync(int requestId, AddPurchaseRequestItemRequest request, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a line.
    /// Satırı çıkarır.
    /// </summary>
    Task<Result> RemoveItemAsync(int requestId, int productId, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends the request for approval.
    /// Talebi onaya gönderir.
    /// </summary>
    Task<Result> SubmitAsync(int requestId, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Approves the request.
    /// Talebi onaylar.
    /// </summary>
    Task<Result> ApproveAsync(int requestId, string approverId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Rejects the request with a reason.
    /// Talebi sebep belirterek reddeder.
    /// </summary>
    Task<Result> RejectAsync(int requestId, RejectPurchaseRequestRequest request, string approverId, CancellationToken cancellationToken = default);
}
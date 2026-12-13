namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests;

/// <summary>
/// Data needed to create a department request with its items. The requester comes from the logged-in user.
/// The supplier is not chosen here; purchasing chooses it when ordering.
/// Departman talebini satırlarıyla oluşturmak için gereken veri. Talep eden kişi oturumdaki kullanıcıdan gelir.
/// Tedarikçi burada seçilmez; satın alma sipariş verirken seçer.
/// </summary>
public record CreatePurchaseRequestRequest(
    string Title,
    string Justification,
    IReadOnlyList<AddPurchaseRequestItemRequest> Items);

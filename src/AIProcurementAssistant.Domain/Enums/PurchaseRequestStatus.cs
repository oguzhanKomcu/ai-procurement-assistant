namespace AIProcurementAssistant.Domain.Enums;

/// <summary>
/// Life cycle of a purchase request. New values are added at the end so stored numbers do not change.
/// Satın alma talebinin yaşam döngüsü. Kayıtlı sayılar değişmesin diye yeni değerler sona eklenir.
/// </summary>
public enum PurchaseRequestStatus
{
    /// <summary>
    /// Created but not sent yet; the requester can still add or remove items.
    /// Oluşturuldu ama henüz gönderilmedi; talep sahibi kalem ekleyip çıkarabilir.
    /// </summary>
    Draft = 1,

    /// <summary>
    /// Sent for approval; items can no longer be changed.
    /// Onaya gönderildi; kalemler artık değiştirilemez.
    /// </summary>
    Submitted = 2,

    /// <summary>
    /// The manager approved it; waiting for purchasing to order or give from stock.
    /// Yönetici onayladı; satın almanın sipariş vermesi veya stoktan vermesi bekleniyor.
    /// </summary>
    Approved = 3,

    /// <summary>
    /// The manager rejected it with a reason. This is a final state.
    /// Yönetici bir gerekçeyle reddetti. Bu son durumdur.
    /// </summary>
    Rejected = 4,

    /// <summary>
    /// Purchasing chose a supplier and placed the order.
    /// Satın alma tedarikçiyi seçti ve siparişi verdi.
    /// </summary>
    Ordered = 5,

    /// <summary>
    /// The goods arrived.
    /// Mallar teslim alındı.
    /// </summary>
    Received = 6,

    /// <summary>
    /// Given from warehouse stock; nothing was bought. Department requests only.
    /// Depo stoğundan verildi; satın alma yapılmadı. Sadece departman talepleri.
    /// </summary>
    Fulfilled = 7
}

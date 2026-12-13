namespace AIProcurementAssistant.Domain.Enums;

/// <summary>
/// Life cycle of a purchase request. New values are added at the end so stored numbers do not change.
/// Satın alma talebinin yaşam döngüsü. Kayıtlı sayılar değişmesin diye yeni değerler sona eklenir.
/// </summary>
public enum PurchaseRequestStatus
{
    Draft = 1,
    Submitted = 2,
    Approved = 3,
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

namespace AIProcurementAssistant.Domain.Enums;

/// <summary>
/// Where the purchase need comes from.
/// Satın alma ihtiyacının nereden geldiği.
/// </summary>
public enum RequestType
{
    /// <summary>
    /// A department needs something (e.g. mice for new staff). Approved by the department manager.
    /// Bir departmanın ihtiyacı (ör. yeni personel için mouse). Departman yöneticisi onaylar.
    /// </summary>
    Department = 1,

    /// <summary>
    /// The purchasing team refills a low-stock product. Stock increases when the goods arrive.
    /// Satın alma ekibi stoğu azalan ürünü yeniler. Mal gelince stok artar.
    /// </summary>
    Replenishment = 2
}

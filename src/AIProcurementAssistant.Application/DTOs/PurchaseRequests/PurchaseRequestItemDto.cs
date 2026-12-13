namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests;

/// <summary>
/// Request line data sent to the UI. UnitPrice is the catalog estimate; OrderedUnitPrice is the real supplier price.
/// UI'a gönderilen talep satırı verisi. UnitPrice katalog tahmini; OrderedUnitPrice gerçek tedarikçi fiyatı.
/// </summary>
public record PurchaseRequestItemDto(
    int ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal LineTotal,
    decimal? OrderedUnitPrice,
    decimal? OrderedLineTotal);

using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests;

/// <summary>
/// Short request data for lists. Lines are not included.
/// Listeler için kısa talep verisi. Satırlar dahil değildir.
/// </summary>
public record PurchaseRequestSummaryDto(
    int Id,
    RequestType Type,
    string Title,
    string RequestedBy,
    PurchaseRequestStatus Status,
    decimal TotalAmount,
    int ItemCount,
    bool CreatedByAgent,
    DateTime CreatedAt);

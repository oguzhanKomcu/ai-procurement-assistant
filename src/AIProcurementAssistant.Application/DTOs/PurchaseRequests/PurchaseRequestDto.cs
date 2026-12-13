using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests;

/// <summary>
/// Full request data with lines, for the detail page.
/// Detay sayfası için satırlarıyla birlikte tam talep verisi.
/// </summary>
public record PurchaseRequestDto(
    int Id,
    RequestType Type,
    string Title,
    string Justification,
    string RequestedBy,
    PurchaseRequestStatus Status,
    int? SupplierId,
    bool CreatedByAgent,
    DateTime CreatedAt,
    DateTime? SubmittedAt,
    string? DecidedBy,
    DateTime? DecidedAt,
    string? RejectionReason,
    string? OrderedBy,
    DateTime? OrderedAt,
    string? ReceivedBy,
    DateTime? ReceivedAt,
    string? FulfilledBy,
    DateTime? FulfilledAt,
    decimal TotalAmount,
    decimal? OrderedTotalAmount,
    IReadOnlyList<PurchaseRequestItemDto> Items);

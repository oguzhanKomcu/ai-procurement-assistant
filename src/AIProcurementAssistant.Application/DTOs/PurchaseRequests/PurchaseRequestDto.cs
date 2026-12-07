using AIProcurementAssistant.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{
    public record PurchaseRequestDto(int Id, string Title, string Justification, string RequestedBy, PurchaseRequestStatus Status, int? SupplierId, bool CreatedByAgent, DateTime CreatedAt, DateTime? SubmittedAt, string? DecidedBy, DateTime? DecidedAt, string? RejectionReason, decimal TotalAmount, IReadOnlyList<PurchaseRequestItemDto> Items);
}

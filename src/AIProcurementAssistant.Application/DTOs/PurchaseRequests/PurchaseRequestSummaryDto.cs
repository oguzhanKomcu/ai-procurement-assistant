using AIProcurementAssistant.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{

    /// <summary>
    /// Short request data for lists. Lines are not included.
    /// Listeler için kısa talep verisi. Satırlar dahil değildir.
    /// </summary>
    public record PurchaseRequestSummaryDto(int Id, string Title, PurchaseRequestStatus Status, decimal TotalAmount, int ItemCount, bool CreatedByAgent, DateTime CreatedAt);
}

using AIProcurementAssistant.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{
    public record PurchaseRequestSummaryDto(int Id, string Title, PurchaseRequestStatus Status, decimal TotalAmount, int ItemCount, bool CreatedByAgent, DateTime CreatedAt);
}

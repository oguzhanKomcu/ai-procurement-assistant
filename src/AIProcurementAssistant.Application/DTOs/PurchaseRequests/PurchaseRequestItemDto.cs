using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{
    public record PurchaseRequestItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
}

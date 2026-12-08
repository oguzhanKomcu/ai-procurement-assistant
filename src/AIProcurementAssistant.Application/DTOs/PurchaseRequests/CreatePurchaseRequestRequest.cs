using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{
    public record CreatePurchaseRequestRequest(string Title, string Justification, int? SupplierId);
}

using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{

    /// <summary>
    /// Data needed to reject a request.
    /// Talebi reddetmek için gereken veri.
    /// </summary>
    public record RejectPurchaseRequestRequest(string Reason);
}

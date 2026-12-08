using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{


    /// <summary>
    /// Request line data sent to the UI.
    /// UI'a gönderilen talep satırı verisi.
    /// </summary>
    public record PurchaseRequestItemDto(int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);
}

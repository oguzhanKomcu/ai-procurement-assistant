using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{

    /// <summary>
    /// Data needed to create a request. The requester comes from the logged-in user.
    /// Talep oluşturmak için gereken veri. Talep eden kişi oturumdaki kullanıcıdan gelir.
    /// </summary>
    public record CreatePurchaseRequestRequest(string Title, string Justification, int? SupplierId);
}

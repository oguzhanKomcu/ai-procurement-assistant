using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests;

/// <summary>
/// Data needed to add a line. Price comes from the product, not the UI.
/// Satır eklemek için gereken veri. Fiyat UI'dan değil, üründen gelir.
/// </summary>
public record AddPurchaseRequestItemRequest(int ProductId, int Quantity);

using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.PurchaseRequests
{
    public record AddPurchaseRequestItemRequest(int ProductId, int Quantity);

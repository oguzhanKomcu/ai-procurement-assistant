using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.Products;
/// <summary>
/// Product data sent to the UI.
/// UI'a gönderilen ürün verisi.
/// </summary>
public record ProductDto(
    int Id, string Name, string Sku, decimal UnitPrice,
    int CurrentStock, int MinimumStock, bool IsCritical,
    int CategoryId, string CategoryName);

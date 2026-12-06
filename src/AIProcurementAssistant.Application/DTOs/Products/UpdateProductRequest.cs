using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.Products;
/// <summary>
/// Data needed to update a product. Id comes from the URL; SKU cannot change.
/// Ürün güncellemek için gereken veri. Id URL'den gelir; SKU değişmez.
/// </summary>
public record UpdateProductRequest(
    int Id, string Name, string Sku, decimal UnitPrice,
    int CurrentStock, int MinimumStock, bool IsCritical,
    int CategoryId);
using System;
using System.Collections.Generic;
using System.Text;

namespace AIProcurementAssistant.Application.DTOs.Products;
/// <summary>
/// Data needed to create a product.
/// Ürün oluşturmak için gereken veri.
/// </summary>
public record CreateProductRequest
    (
    string Name, string Sku, decimal UnitPrice,
    int MinimumStock, int CategoryId);



using AIProcurementAssistant.Application.DTOs.Products;

namespace AIProcurementAssistant.Web.Models.Products;

public class ProductListViewModel
{

    public IReadOnlyList<ProductDto> Products { get; init; } = [];

    public bool CriticalOnly { get; init; }
}
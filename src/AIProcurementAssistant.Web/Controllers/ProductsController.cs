using AIProcurementAssistant.Application.DTOs.Products;
using AIProcurementAssistant.Application.Services.Products;
using AIProcurementAssistant.Web.Models.Products;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

public class ProductsController : Controller
{

    private readonly IProductService _productService;
    public ProductsController( IProductService productService)
    {
        _productService = productService;
    }


    public async Task<IActionResult> Index(bool criticalOnly, CancellationToken cancellationToken)
    {
        IReadOnlyList<ProductDto> products;
        if (criticalOnly)
        {
            products = await _productService.GetCriticalAsync(cancellationToken);
        }
        else
        {
            products = await _productService.GetAllAsync(cancellationToken);
        }

        var model = new ProductListViewModel
        {
            Products = products,
            CriticalOnly = criticalOnly
        };

        return View(model);

    }


}

using AIProcurementAssistant.Application.Services.Products;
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
        if (criticalOnly)
        {
            var criticalProducts = await _productService.GetCriticalAsync(cancellationToken);
            return Content($"{criticalProducts.Count} products");
        }
        else
        {
            var allProducts = await _productService.GetAllAsync(cancellationToken);
            return Content($"{allProducts.Count} products");
        }
       
    }


}

using AIProcurementAssistant.Application.DTOs.PurchaseRequests;
using AIProcurementAssistant.Application.Services.Products;
using AIProcurementAssistant.Application.Services.PurchaseRequests;
using AIProcurementAssistant.Web.Models.PurchaseRequests;
using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// Shows and creates the current user's purchase requests.
/// Giriş yapan kullanıcının satın alma taleplerini gösterir ve oluşturur.
/// </summary>
public class PurchaseRequestsController : Controller
{
    private readonly IPurchaseRequestService _purchaseRequestService;
    private readonly IProductService _productService;
    private readonly ICurrentUserService _currentUserService;

    public PurchaseRequestsController(
        IPurchaseRequestService purchaseRequestService,
        IProductService productService,
        ICurrentUserService currentUserService)
    {
        _purchaseRequestService = purchaseRequestService;
        _productService = productService;
        _currentUserService = currentUserService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var requests = await _purchaseRequestService.GetMyRequestsAsync(_currentUserService.UserId, cancellationToken);
        return View(requests);
    }

    public async Task<IActionResult> Details(int id, CancellationToken cancellationToken)
    {
        var result = await _purchaseRequestService.GetByIdAsync(id, cancellationToken);
        if (result.IsFailure)
        {
            return NotFound();
        }

        return View(result.Value);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new CreatePurchaseRequestViewModel();
        await LoadProductsAsync(model, cancellationToken);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePurchaseRequestViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            await LoadProductsAsync(model, cancellationToken);
            return View(model);
        }

        var items = new List<AddPurchaseRequestItemRequest>
        {
            // Required check above guarantees a value. / Yukarıdaki Required kontrolü değeri garanti eder.
            new(model.ProductId!.Value, model.Quantity)
        };
        var request = new CreatePurchaseRequestRequest(model.Title, model.Justification, items);
        var result = await _purchaseRequestService.CreateAsync(request, _currentUserService.UserId, cancellationToken: cancellationToken);

        if (result.IsFailure)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "The request could not be created.");
            await LoadProductsAsync(model, cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Draft created.";
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    /// <summary>
    /// Fills the product dropdown. The list is not posted back, so reload it before every form view.
    /// Ürün açılır listesini doldurur. Liste formdan geri gelmez; her form gösteriminden önce yeniden yüklenir.
    /// </summary>
    private async Task LoadProductsAsync(CreatePurchaseRequestViewModel model, CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        model.Products = products.Select(p => new SelectListItem($"{p.Name} ({p.UnitPrice:N2} ₺)", p.Id.ToString()));
    }
}

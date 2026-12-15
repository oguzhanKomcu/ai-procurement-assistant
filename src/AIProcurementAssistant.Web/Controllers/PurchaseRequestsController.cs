using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.PurchaseRequests;
using AIProcurementAssistant.Application.Services.Products;
using AIProcurementAssistant.Application.Services.PurchaseRequests;
using AIProcurementAssistant.Domain.Enums;
using AIProcurementAssistant.Web.Models.PurchaseRequests;
using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// Shows, creates and edits the current user's purchase requests.
/// Giriş yapan kullanıcının satın alma taleplerini gösterir, oluşturur ve düzenler.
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

        var request = result.Value;
        var model = new PurchaseRequestDetailsViewModel
        {
            Request = request,

            // Only the owner can edit, and only while it is a draft. / Sadece sahibi düzenler, o da taslakken.
            CanEdit = request.Status == PurchaseRequestStatus.Draft
                && request.RequestedBy == _currentUserService.UserId
        };

        // The dropdown is needed only when the form is shown. / Açılır liste sadece form görünürse lazım.
        if (model.CanEdit)
        {
            model.Products = await GetProductOptionsAsync(cancellationToken);
        }

        return View(model);
    }

    public async Task<IActionResult> Create(CancellationToken cancellationToken)
    {
        var model = new CreatePurchaseRequestViewModel
        {
            Products = await GetProductOptionsAsync(cancellationToken)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreatePurchaseRequestViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            model.Products = await GetProductOptionsAsync(cancellationToken);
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
            model.Products = await GetProductOptionsAsync(cancellationToken);
            return View(model);
        }

        TempData["Success"] = "Draft created.";
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int id, AddItemViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            // ModelState is lost after a redirect, so carry the first error in TempData.
            // Redirect sonrası ModelState kaybolur; ilk hatayı TempData ile taşı.
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        var item = new AddPurchaseRequestItemRequest(model.ProductId!.Value, model.Quantity);
        var result = await _purchaseRequestService.AddItemAsync(id, item, _currentUserService.UserId, cancellationToken);

        SetResultMessage(result, "Item added.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int id, int productId, CancellationToken cancellationToken)
    {
        var result = await _purchaseRequestService.RemoveItemAsync(id, productId, _currentUserService.UserId, cancellationToken);

        SetResultMessage(result, "Item removed.");
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(int id, CancellationToken cancellationToken)
    {
        var result = await _purchaseRequestService.SubmitAsync(id, _currentUserService.UserId, cancellationToken);

        SetResultMessage(result, "Request sent for approval.");
        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Puts a success or error message in TempData for the next page.
    /// Sonraki sayfa için TempData'ya başarı veya hata mesajı koyar.
    /// </summary>
    private void SetResultMessage(Result result, string successMessage)
    {
        if (result.IsSuccess)
        {
            TempData["Success"] = successMessage;
        }
        else
        {
            TempData["Error"] = result.Error;
        }
    }

    /// <summary>
    /// Builds the product dropdown options. Lists are not posted back, so call this before every form view.
    /// Ürün açılır listesinin seçeneklerini hazırlar. Liste formdan geri gelmez; her form gösteriminden önce çağrılır.
    /// </summary>
    private async Task<IEnumerable<SelectListItem>> GetProductOptionsAsync(CancellationToken cancellationToken)
    {
        var products = await _productService.GetAllAsync(cancellationToken);
        return products.Select(p => new SelectListItem($"{p.Name} ({p.UnitPrice:N2} ₺)", p.Id.ToString()));
    }
}
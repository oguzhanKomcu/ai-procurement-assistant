using AIProcurementAssistant.Application.Services.PurchaseRequests;
using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// Shows the current user's purchase requests.
/// Giriş yapan kullanıcının satın alma taleplerini gösterir.
/// </summary>
public class PurchaseRequestsController : Controller
{
    private readonly IPurchaseRequestService _purchaseRequestService;
    private readonly ICurrentUserService _currentUserService;

    public PurchaseRequestsController(IPurchaseRequestService purchaseRequestService, ICurrentUserService currentUserService)
    {
        _purchaseRequestService = purchaseRequestService;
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
}
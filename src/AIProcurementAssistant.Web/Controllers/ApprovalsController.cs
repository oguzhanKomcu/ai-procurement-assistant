using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.DTOs.PurchaseRequests;
using AIProcurementAssistant.Application.Services.PurchaseRequests;
using AIProcurementAssistant.Web.Models.PurchaseRequests;
using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// Lists submitted requests and lets a manager approve or reject them.
/// Gönderilmiş talepleri listeler; yöneticinin onaylamasını veya reddetmesini sağlar.
/// </summary>
public class ApprovalsController : Controller
{
    private readonly IPurchaseRequestService _purchaseRequestService;
    private readonly ICurrentUserService _currentUserService;

    public ApprovalsController(
        IPurchaseRequestService purchaseRequestService,
        ICurrentUserService currentUserService)
    {
        _purchaseRequestService = purchaseRequestService;
        _currentUserService = currentUserService;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var requests = await _purchaseRequestService.GetPendingAsync(cancellationToken);
        return View(requests);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Approve(int id, CancellationToken cancellationToken)
    {
        var result = await _purchaseRequestService.ApproveAsync(id, _currentUserService.UserId, cancellationToken);

        SetResultMessage(result, "Request approved.");
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reject(int id, RejectViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            // ModelState is lost after a redirect, so carry the first error in TempData.
            // Redirect sonrası ModelState kaybolur; ilk hatayı TempData ile taşı.
            TempData["Error"] = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var request = new RejectPurchaseRequestRequest(model.Reason);
        var result = await _purchaseRequestService.RejectAsync(id, request, _currentUserService.UserId, cancellationToken);

        SetResultMessage(result, "Request rejected.");
        return RedirectToAction(nameof(Index));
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
}

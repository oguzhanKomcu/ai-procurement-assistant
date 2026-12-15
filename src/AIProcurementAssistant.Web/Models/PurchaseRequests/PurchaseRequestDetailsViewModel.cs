using AIProcurementAssistant.Application.DTOs.PurchaseRequests;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AIProcurementAssistant.Web.Models.PurchaseRequests;

/// <summary>
/// Data for the request details page.
/// Talep detay sayfasının verisi.
/// </summary>
public class PurchaseRequestDetailsViewModel
{
    /// <summary>
    /// The request with its items.
    /// Kalemleriyle birlikte talep.
    /// </summary>
    public PurchaseRequestDto Request { get; set; } = null!;

    /// <summary>
    /// True if the request is a draft and belongs to the current user.
    /// Talep taslaksa ve giriş yapan kullanıcınınsa true.
    /// </summary>
    public bool CanEdit { get; set; }

    /// <summary>
    /// Options for the add item dropdown. Empty when the page is read-only.
    /// Kalem ekleme açılır listesinin seçenekleri. Sayfa salt okunursa boştur.
    /// </summary>
    public IEnumerable<SelectListItem> Products { get; set; } = [];
}
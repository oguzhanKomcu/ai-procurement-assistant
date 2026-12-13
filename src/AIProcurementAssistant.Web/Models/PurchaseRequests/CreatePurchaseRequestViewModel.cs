using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AIProcurementAssistant.Web.Models.PurchaseRequests;

/// <summary>
/// Form data for a new purchase request with its first item.
/// Yeni satın alma talebi ve ilk ürünü için form verisi.
/// </summary>
public class CreatePurchaseRequestViewModel
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Justification { get; set; } = string.Empty;

    // Nullable so an empty selection gives our message, not "The value '' is invalid."
    // Boş seçim "The value '' is invalid." yerine bizim mesajımızı versin diye nullable.
    [Display(Name = "Product")]
    [Required(ErrorMessage = "Please select a product.")]
    public int? ProductId { get; set; }

    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;

    // Dropdown options; filled by the controller, not posted back.
    // Açılır liste seçenekleri; controller doldurur, formdan geri gelmez.
    [ValidateNever]
    public IEnumerable<SelectListItem> Products { get; set; } = [];
}

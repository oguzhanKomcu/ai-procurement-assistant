using System.ComponentModel.DataAnnotations;

namespace AIProcurementAssistant.Web.Models.PurchaseRequests;

/// <summary>
/// Data posted by the add item form on the details page.
/// Detay sayfasındaki kalem ekleme formundan gelen veri.
/// </summary>
public class AddItemViewModel
{
    /// <summary>
    /// Selected product. Nullable so an empty choice gives our own message.
    /// Seçilen ürün. Boş seçimde kendi mesajımız çıksın diye nullable.
    /// </summary>
    [Display(Name = "Product")]
    [Required(ErrorMessage = "Please select a product.")]
    public int? ProductId { get; set; }

    /// <summary>
    /// How many units to add.
    /// Kaç adet ekleneceği.
    /// </summary>
    [Range(1, 1000)]
    public int Quantity { get; set; } = 1;
}
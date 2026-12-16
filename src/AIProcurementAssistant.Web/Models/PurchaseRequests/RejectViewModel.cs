using System.ComponentModel.DataAnnotations;

namespace AIProcurementAssistant.Web.Models.PurchaseRequests;

/// <summary>
/// Data posted by the reject form on the approvals page.
/// Onay sayfasındaki reddetme formundan gelen veri.
/// </summary>
public class RejectViewModel
{
    /// <summary>
    /// Why the request is rejected. The requester sees this.
    /// Talebin neden reddedildiği. Talep sahibi bunu görür.
    /// </summary>
    [Required(ErrorMessage = "Please write a reason to reject.")]
    [StringLength(1000)]
    public string Reason { get; set; } = string.Empty;
}

using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// Switches the demo user. Only for testing until Identity is added.
/// Demo kullanıcıyı değiştirir. Identity eklenene kadar sadece test için.
/// </summary>
public class DevUserController : Controller
{
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Switch(string userId, string? returnUrl)
    {
        if (FakeUsers.Exists(userId))
        {
            Response.Cookies.Append(FakeCurrentUserService.CookieName, userId, new CookieOptions
            {
                HttpOnly = true,                // JavaScript cannot read it. / JavaScript okuyamaz.
                SameSite = SameSiteMode.Lax,
                IsEssential = true,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });
        }

        // Only go back to a page of this site (open redirect protection).
        // Sadece bu sitenin bir sayfasına geri dön (open redirect koruması).
        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return LocalRedirect(returnUrl);
        }

        return RedirectToAction("Index", "Home");
    }
}

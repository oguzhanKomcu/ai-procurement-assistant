using AIProcurementAssistant.Application.Services.Assistant;
using AIProcurementAssistant.Web.Models.Assistant;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// A simple question-and-answer page with the AI model.
/// Yapay zekâ modeliyle basit soru-cevap sayfası.
/// </summary>
public class AssistantController : Controller
{
    private readonly IAssistantService _assistantService;

    public AssistantController(IAssistantService assistantService)
    {
        _assistantService = assistantService;
    }

    /// <summary>
    /// Shows the empty question form.
    /// Boş soru formunu gösterir.
    /// </summary>
    public IActionResult Index()
    {
        return View(new AskViewModel());
    }

    /// <summary>
    /// Sends the question to the model and shows the answer on the same page.
    /// Soruyu modele gönderir ve cevabı aynı sayfada gösterir.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(AskViewModel model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _assistantService.AskAsync(model.Question, cancellationToken);
        if (result.IsFailure)
        {
            // Not tied to a field, so it shows in the validation summary.
            // Bir alana bağlı değil; bu yüzden validation summary'de görünür.
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(model);
        }

        // No database change, so no redirect (PRG) is needed.
        // Veritabanı değişmiyor; bu yüzden redirect (PRG) gerekmiyor.
        model.Answer = result.Value.Text;
        model.Sources = result.Value.Sources;
        return View(model);
    }
}
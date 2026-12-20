using AIProcurementAssistant.Application.Services.Knowledge;
using AIProcurementAssistant.Web.Models.Knowledge;
using AIProcurementAssistant.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace AIProcurementAssistant.Web.Controllers;

/// <summary>
/// The documents the assistant answers from. Everyone can see the list; only purchasing can change it.
/// Asistanın cevap verdiği belgeler. Listeyi herkes görür; sadece satın alma değiştirebilir.
/// </summary>
public class KnowledgeController : Controller
{
    private const string NotAllowedMessage = "Only the purchasing team can manage the documents.";

    private readonly IKnowledgeService _knowledgeService;
    private readonly ICurrentUserService _currentUser;

    public KnowledgeController(IKnowledgeService knowledgeService, ICurrentUserService currentUser)
    {
        _knowledgeService = knowledgeService;
        _currentUser = currentUser;
    }

    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var model = new KnowledgeIndexViewModel { CanManage = _currentUser.IsPurchasing };

        var documents = await _knowledgeService.ListDocumentsAsync(cancellationToken);
        if (documents.IsFailure)
        {
            TempData["Error"] = documents.Error;
            return View(model);
        }

        model.Documents = documents.Value.Where(d => !d.IsDeleted).ToList();
        model.DeletedDocuments = documents.Value.Where(d => d.IsDeleted).ToList();

        var activity = await _knowledgeService.ListActivityAsync(cancellationToken);
        if (activity.IsSuccess)
        {
            model.Activity = activity.Value;
        }

        return View(model);
    }

    /// <summary>
    /// Uploads a PDF/TXT/MD file and indexes it. The size limit is a bit above the 20 MB rule,
    /// so a 21 MB file gets our friendly message instead of a server error page.
    /// PDF/TXT/MD dosyası yükler ve indeksler. Boyut limiti 20 MB kuralından biraz fazla,
    /// böylece 21 MB'lık dosya sunucu hata sayfası yerine bizim mesajımızı alır.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(25 * 1024 * 1024)]
    [RequestFormLimits(MultipartBodyLengthLimit = 25 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        // The button is hidden for others, but a request can still be sent by hand: check on the server.
        // Buton diğerlerine gizli, ama istek elle de gönderilebilir: sunucuda kontrol et.
        if (!_currentUser.IsPurchasing)
        {
            TempData["Error"] = NotAllowedMessage;
            return RedirectToAction(nameof(Index));
        }

        if (file is null || file.Length == 0)
        {
            TempData["Error"] = "Please choose a file.";
            return RedirectToAction(nameof(Index));
        }

        // The bytes are needed twice: to read the text and to save the original file.
        // Byte'lar iki kere lazım: metni okumak ve orijinal dosyayı saklamak için.
        using var memory = new MemoryStream();
        await file.CopyToAsync(memory, cancellationToken);

        var result = await _knowledgeService.UploadDocumentAsync(file.FileName, memory.ToArray(), _currentUser.UserId, cancellationToken);
        if (result.IsSuccess)
        {
            var verb = result.Value.IsUpdate ? "was updated (new version)" : "was added";
            TempData["Success"] = $"{Path.GetFileName(file.FileName)} {verb}: {result.Value.ChunkCount} chunks.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string name, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsPurchasing)
        {
            TempData["Error"] = NotAllowedMessage;
            return RedirectToAction(nameof(Index));
        }

        var result = await _knowledgeService.DeleteDocumentAsync(name, _currentUser.UserId, cancellationToken);
        if (result.IsSuccess)
        {
            TempData["Success"] = $"{name} was deleted. You can restore it from the deleted documents list.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Brings a soft deleted document back. / Soft delete edilmiş belgeyi geri getirir.
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Restore(string name, CancellationToken cancellationToken)
    {
        if (!_currentUser.IsPurchasing)
        {
            TempData["Error"] = NotAllowedMessage;
            return RedirectToAction(nameof(Index));
        }

        var result = await _knowledgeService.RestoreDocumentAsync(name, _currentUser.UserId, cancellationToken);
        if (result.IsSuccess)
        {
            TempData["Success"] = $"{name} was restored: {result.Value} chunks.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Creates all chunks again from the saved files (e.g. after changing the embedding model).
    /// Kayıtlı dosyalardan bütün parçaları yeniden oluşturur (ör. embedding modeli değişince).
    /// </summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Rebuild(CancellationToken cancellationToken)
    {
        if (!_currentUser.IsPurchasing)
        {
            TempData["Error"] = NotAllowedMessage;
            return RedirectToAction(nameof(Index));
        }

        var result = await _knowledgeService.RebuildIndexAsync(cancellationToken);
        if (result.IsSuccess)
        {
            TempData["Success"] = $"Knowledge base rebuilt: {result.Value} chunks.";
        }
        else
        {
            TempData["Error"] = result.Error;
        }

        return RedirectToAction(nameof(Index));
    }
}

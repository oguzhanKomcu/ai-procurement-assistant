using AIProcurementAssistant.Application.Abstractions.AI;

namespace AIProcurementAssistant.Web.Models.Knowledge;

/// <summary>
/// The document lists, the audit log and whether the user may change them.
/// Belge listeleri, audit log ve kullanıcının bunları değiştirip değiştiremeyeceği.
/// </summary>
public class KnowledgeIndexViewModel
{
    /// <summary>
    /// Documents the assistant uses. / Asistanın kullandığı belgeler.
    /// </summary>
    public IReadOnlyList<KnowledgeDocumentInfo> Documents { get; set; } = [];

    /// <summary>
    /// Soft deleted documents; they can be restored. / Soft delete edilmiş belgeler; geri getirilebilir.
    /// </summary>
    public IReadOnlyList<KnowledgeDocumentInfo> DeletedDocuments { get; set; } = [];

    /// <summary>
    /// The latest audit log lines. / En son audit log satırları.
    /// </summary>
    public IReadOnlyList<KnowledgeDocumentEvent> Activity { get; set; } = [];

    /// <summary>
    /// Only the purchasing team can upload, delete, restore and rebuild.
    /// Sadece satın alma ekibi yükleme, silme, geri getirme ve yeniden oluşturma yapabilir.
    /// </summary>
    public bool CanManage { get; set; }
}

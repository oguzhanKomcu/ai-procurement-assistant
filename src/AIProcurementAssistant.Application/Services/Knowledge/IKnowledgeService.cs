using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Application.Common;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// Manages the company documents of the assistant and searches them.
/// Asistanın şirket belgelerini yönetir ve içlerinde arama yapar.
/// </summary>
public interface IKnowledgeService
{
    /// <summary>
    /// Reads the file, splits it, creates embeddings and saves it. Same name = new version (update).
    /// Dosyayı okur, böler, embedding üretir ve kaydeder. Aynı ad = yeni versiyon (güncelleme).
    /// </summary>
    Task<Result<DocumentUploadResult>> UploadDocumentAsync(string fileName, byte[] content, string uploadedBy,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft delete: the assistant stops using the document, but it can be restored.
    /// Soft delete: asistan belgeyi artık kullanmaz, ama geri getirilebilir.
    /// </summary>
    Task<Result> DeleteDocumentAsync(string name, string deletedBy, CancellationToken cancellationToken = default);

    /// <summary>
    /// Brings a deleted document back; its chunks are created again from the saved file.
    /// Silinmiş belgeyi geri getirir; parçaları kayıtlı dosyadan yeniden oluşturulur.
    /// </summary>
    Task<Result<int>> RestoreDocumentAsync(string name, string restoredBy, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all documents (active and deleted).
    /// Bütün belgeleri listeler (aktif ve silinmiş).
    /// </summary>
    Task<Result<IReadOnlyList<KnowledgeDocumentInfo>>> ListDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// The latest audit log lines (upload, update, delete, restore).
    /// En son audit log satırları (yükleme, güncelleme, silme, geri getirme).
    /// </summary>
    Task<Result<IReadOnlyList<KnowledgeDocumentEvent>>> ListActivityAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Creates all chunks and embeddings again from the active files (e.g. after changing the model).
    /// Aktif dosyalardan bütün parçaları ve embedding'leri yeniden oluşturur (ör. model değişince).
    /// </summary>
    Task<Result<int>> RebuildIndexAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the chunks most related to the question.
    /// Soruyla en ilgili parçaları bulur.
    /// </summary>
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(string question, CancellationToken cancellationToken = default);
}

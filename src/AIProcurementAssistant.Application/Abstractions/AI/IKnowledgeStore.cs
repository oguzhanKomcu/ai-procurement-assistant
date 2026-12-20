namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// Stores the uploaded documents, their chunks and the audit log, and finds the most similar chunks (vector database).
/// Yüklenen belgeleri, parçalarını ve audit log'u saklar, en benzer parçaları bulur (vektör veritabanı).
/// </summary>
public interface IKnowledgeStore
{
    /// <summary>
    /// Saves a document, replaces its chunks and writes the audit log in one transaction.
    /// Returns true if a document with this name already existed (an update).
    /// Belgeyi kaydeder, parçalarını değiştirir ve audit log'u tek transaction'da yazar.
    /// Bu adda belge zaten varsa (güncelleme) true döner.
    /// </summary>
    Task<bool> SaveDocumentAsync(KnowledgeDocument document, IReadOnlyList<KnowledgeChunk> chunks, string? details,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Soft delete: marks the document as deleted and removes its chunks from search. Returns false if not found.
    /// Soft delete: belgeyi silindi olarak işaretler ve parçalarını aramadan çıkarır. Bulunamazsa false döner.
    /// </summary>
    Task<bool> DeleteDocumentAsync(string name, string deletedBy, CancellationToken cancellationToken = default);

    /// <summary>
    /// Brings a soft deleted document back with new chunks. Returns false if it is not deleted.
    /// Soft delete edilmiş belgeyi yeni parçalarla geri getirir. Silinmiş değilse false döner.
    /// </summary>
    Task<bool> RestoreDocumentAsync(string name, IReadOnlyList<KnowledgeChunk> chunks, string restoredBy,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns one document with its bytes, also if it is deleted. Null if not found.
    /// Tek bir belgeyi byte'larıyla döner, silinmiş olsa bile. Bulunamazsa null.
    /// </summary>
    Task<KnowledgeDocument?> GetDocumentAsync(string name, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all documents (active and deleted), newest first.
    /// Bütün belgeleri listeler (aktif ve silinmiş), en yenisi önce.
    /// </summary>
    Task<IReadOnlyList<KnowledgeDocumentInfo>> ListDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the active documents with their bytes (used to rebuild the index).
    /// Aktif belgeleri byte'larıyla döner (indeksi yeniden oluşturmak için).
    /// </summary>
    Task<IReadOnlyList<KnowledgeDocument>> GetActiveDocumentsAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes all chunks and saves the new ones (documents are kept).
    /// Bütün parçaları siler ve yenilerini kaydeder (belgeler kalır).
    /// </summary>
    Task ReplaceAllChunksAsync(IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);

    /// <summary>
    /// The latest audit log lines, newest first.
    /// En son audit log satırları, en yenisi önce.
    /// </summary>
    Task<IReadOnlyList<KnowledgeDocumentEvent>> ListEventsAsync(int top, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the chunks closest to the query embedding.
    /// Sorgu embedding'ine en yakın parçaları bulur.
    /// </summary>
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(ReadOnlyMemory<float> queryEmbedding, int top,
        CancellationToken cancellationToken = default);
}

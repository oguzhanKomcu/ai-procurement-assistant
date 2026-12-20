namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// Stores document chunks and finds the most similar ones (vector database).
/// Belge parçalarını saklar ve en benzerlerini bulur (vektör veritabanı).
/// </summary>
public interface IKnowledgeStore
{
    /// <summary>
    /// Deletes all chunks and saves the new ones.
    /// Bütün parçaları siler ve yenilerini kaydeder.
    /// </summary>
    Task ReplaceAllAsync(IReadOnlyList<KnowledgeChunk> chunks, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the chunks closest to the query embedding.
    /// Sorgu embedding'ine en yakın parçaları bulur.
    /// </summary>
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(ReadOnlyMemory<float> queryEmbedding, int top,
        CancellationToken cancellationToken = default);
}
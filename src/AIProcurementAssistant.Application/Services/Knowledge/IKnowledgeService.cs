using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Application.Common;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// Builds the knowledge base from documents and searches it.
/// Belgelerden bilgi tabanını oluşturur ve içinde arama yapar.
/// </summary>
public interface IKnowledgeService
{
    /// <summary>
    /// Reads all documents, splits them, creates embeddings and saves them. Returns the chunk count.
    /// Bütün belgeleri okur, böler, embedding üretir ve kaydeder. Parça sayısını döner.
    /// </summary>
    Task<Result<int>> RebuildIndexAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds the chunks most related to the question.
    /// Soruyla en ilgili parçaları bulur.
    /// </summary>
    Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(string question, CancellationToken cancellationToken = default);
}
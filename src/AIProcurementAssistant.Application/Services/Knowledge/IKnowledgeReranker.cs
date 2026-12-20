using AIProcurementAssistant.Application.Abstractions.AI;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// Second step of the search: picks the candidates that really answer the question.
/// Vector search finds "similar" text; the reranker checks if it is "useful".
/// Aramanın ikinci adımı: soruyu gerçekten cevaplayan adayları seçer.
/// Vektör araması "benzer" metni bulur; reranker "işe yarar" mı diye kontrol eder.
/// </summary>
public interface IKnowledgeReranker
{
    /// <summary>
    /// Returns at most <paramref name="top"/> candidates, the most useful first. Empty if none answers the question.
    /// En fazla <paramref name="top"/> aday döner, en faydalısı önce. Hiçbiri cevaplamıyorsa boş döner.
    /// </summary>
    Task<IReadOnlyList<KnowledgeSearchResult>> RerankAsync(string question, IReadOnlyList<KnowledgeSearchResult> candidates,
        int top, CancellationToken cancellationToken = default);
}

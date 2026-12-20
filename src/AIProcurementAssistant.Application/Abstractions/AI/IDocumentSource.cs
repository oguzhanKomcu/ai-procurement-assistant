namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// Reads the company documents (policies, guides).
/// Şirket belgelerini (politikalar, kılavuzlar) okur.
/// </summary>
public interface IDocumentSource
{
    Task<IReadOnlyList<SourceDocument>> GetDocumentsAsync(CancellationToken cancellationToken = default);
}
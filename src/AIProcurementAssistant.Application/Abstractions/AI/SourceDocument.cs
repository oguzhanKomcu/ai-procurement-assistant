namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// A company document to be indexed for RAG.
/// RAG için indekslenecek şirket belgesi.
/// </summary>
public record SourceDocument(string Name, string Text);
namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// A piece of a document with its embedding vector. Page is null for files without pages.
/// Bir belge parçası ve onun embedding vektörü. Sayfası olmayan dosyalarda Page null olur.
/// </summary>
public record KnowledgeChunk(string Source, int? Page, string Content, ReadOnlyMemory<float> Embedding);

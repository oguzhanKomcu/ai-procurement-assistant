namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// A piece of a document with its embedding vector.
/// Bir belge parçası ve onun embedding vektörü.
/// </summary>
public record KnowledgeChunk(string Source, string Content, ReadOnlyMemory<float> Embedding);
namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// A chunk found by vector search. Smaller distance means more similar.
/// Vektör aramasıyla bulunan parça. Mesafe küçükse daha benzer.
/// </summary>
public record KnowledgeSearchResult(string Source, int? Page, string Content, double Distance);

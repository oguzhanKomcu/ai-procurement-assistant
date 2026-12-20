namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// One line of the audit log: who did what to which document, and when.
/// Audit log'un bir satırı: kim, hangi belgeye, ne zaman, ne yaptı.
/// </summary>
public record KnowledgeDocumentEvent(string DocumentName, string Action, string UserId, DateTime CreatedAtUtc, string? Details);

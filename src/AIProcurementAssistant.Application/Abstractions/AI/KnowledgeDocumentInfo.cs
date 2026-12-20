namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// A row of the document list (without the file bytes). DeletedAtUtc is set when the document is soft deleted.
/// Belge listesinin bir satırı (dosya byte'ları olmadan). Belge soft delete edildiyse DeletedAtUtc doludur.
/// </summary>
public record KnowledgeDocumentInfo(
    string Name,
    string UploadedBy,
    DateTime UploadedAtUtc,
    int SizeBytes,
    int ChunkCount,
    string? DeletedBy,
    DateTime? DeletedAtUtc)
{
    public bool IsDeleted => DeletedAtUtc is not null;
}

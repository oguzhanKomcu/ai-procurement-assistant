namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// An uploaded file. The original bytes are kept so the index can be rebuilt later.
/// Yüklenmiş bir dosya. İndeks sonradan yeniden oluşturulabilsin diye orijinal byte'lar saklanır.
/// </summary>
public record KnowledgeDocument(string Name, byte[] Content, string UploadedBy, DateTime UploadedAtUtc);

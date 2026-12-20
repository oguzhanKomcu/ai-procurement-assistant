namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// Result of an upload. IsUpdate = a document with the same name was replaced.
/// Yüklemenin sonucu. IsUpdate = aynı adlı bir belgenin yerine geçti.
/// </summary>
public record DocumentUploadResult(int ChunkCount, bool IsUpdate);

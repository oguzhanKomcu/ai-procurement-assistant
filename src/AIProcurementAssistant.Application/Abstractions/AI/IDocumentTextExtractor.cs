namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// Reads the plain text of an uploaded file (PDF, TXT, MD).
/// Yüklenen dosyanın düz metnini okur (PDF, TXT, MD).
/// </summary>
public interface IDocumentTextExtractor
{
    /// <summary>
    /// True if this file type is supported (by extension).
    /// Bu dosya türü destekleniyorsa true (uzantıya göre).
    /// </summary>
    bool CanExtract(string fileName);

    /// <summary>
    /// Returns the text page by page. Throws InvalidDataException if the file cannot be read.
    /// Metni sayfa sayfa döner. Dosya okunamazsa InvalidDataException fırlatır.
    /// </summary>
    IReadOnlyList<DocumentPage> ExtractPages(string fileName, byte[] content);
}

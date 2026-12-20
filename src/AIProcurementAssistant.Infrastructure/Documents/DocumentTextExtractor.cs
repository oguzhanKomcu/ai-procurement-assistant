using System.Text;
using AIProcurementAssistant.Application.Abstractions.AI;
using UglyToad.PdfPig;

namespace AIProcurementAssistant.Infrastructure.Documents;

/// <summary>
/// Reads text from PDF files with PdfPig, and from TXT/MD files directly.
/// PDF dosyalarından PdfPig ile, TXT/MD dosyalarından doğrudan metin okur.
/// </summary>
public class DocumentTextExtractor : IDocumentTextExtractor
{
    // Every real PDF file starts with these bytes. / Her gerçek PDF dosyası bu byte'larla başlar.
    private static readonly byte[] PdfSignature = "%PDF-"u8.ToArray();

    public bool CanExtract(string fileName)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        return extension is ".pdf" or ".txt" or ".md";
    }

    public IReadOnlyList<DocumentPage> ExtractPages(string fileName, byte[] content)
    {
        if (Path.GetExtension(fileName).Equals(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return ExtractPdf(content);
        }

        // TXT/MD: the whole file is one "page" without a number.
        // TXT/MD: bütün dosya numarasız tek bir "sayfa"dır.
        return [new DocumentPage(null, Encoding.UTF8.GetString(content))];
    }

    private static IReadOnlyList<DocumentPage> ExtractPdf(byte[] content)
    {
        // The extension can be renamed; check the content. / Uzantı değiştirilebilir; içeriğe bak.
        if (!content.AsSpan().StartsWith(PdfSignature))
        {
            throw new InvalidDataException("The file is not a valid PDF.");
        }

        try
        {
            var pages = new List<DocumentPage>();
            using var pdf = PdfDocument.Open(content);

            foreach (var page in pdf.GetPages())
            {
                // Join the words with spaces; page.Text sometimes glues words together.
                // Kelimeleri boşlukla birleştir; page.Text bazen kelimeleri birbirine yapıştırır.
                var text = string.Join(' ', page.GetWords().Select(w => w.Text));
                pages.Add(new DocumentPage(page.Number, text));
            }

            return pages;
        }
        catch (Exception exception) when (exception is not OperationCanceledException)
        {
            // Broken or password-protected PDF: turn PdfPig's errors into one known exception,
            // so the Application layer does not need to know PdfPig.
            // Bozuk veya şifreli PDF: PdfPig'in hatalarını bilinen tek bir exception'a çevir,
            // böylece Application katmanı PdfPig'i bilmek zorunda kalmaz.
            throw new InvalidDataException("The PDF could not be read. It may be damaged or password-protected.", exception);
        }
    }
}

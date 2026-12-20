using AIProcurementAssistant.Application.Abstractions.AI;

namespace AIProcurementAssistant.Infrastructure.Documents;

/// <summary>
/// Reads the markdown documents from the Documents folder next to the app.
/// Uygulamanın yanındaki Documents klasöründen markdown belgeleri okur.
/// </summary>
public class FileDocumentSource : IDocumentSource
{
    public async Task<IReadOnlyList<SourceDocument>> GetDocumentsAsync(CancellationToken cancellationToken = default)
    {
        // AppContext.BaseDirectory = the folder of the running app (bin/Debug/net10.0).
        // AppContext.BaseDirectory = çalışan uygulamanın klasörü (bin/Debug/net10.0).
        var folder = Path.Combine(AppContext.BaseDirectory, "Documents");
        if (!Directory.Exists(folder))
        {
            return [];
        }

        var documents = new List<SourceDocument>();
        foreach (var path in Directory.GetFiles(folder, "*.md"))
        {
            var text = await File.ReadAllTextAsync(path, cancellationToken);
            documents.Add(new SourceDocument(Path.GetFileName(path), text));
        }

        return documents;
    }
}
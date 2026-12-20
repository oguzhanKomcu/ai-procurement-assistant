using System.Data.Common;
using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Application.Common;
using Microsoft.Extensions.AI;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// RAG indexing and search: documents → chunks → embeddings → vector database.
/// RAG indeksleme ve arama: belgeler → parçalar → embedding'ler → vektör veritabanı.
/// </summary>
public class KnowledgeService : IKnowledgeService
{
    // How many chunks to give the model. / Modele kaç parça verileceği.
    private const int TopResults = 3;

    // Chunks farther than this are not related to the question (0 = same, 2 = opposite).
    // Bundan uzak parçalar soruyla ilgili değildir (0 = aynı, 2 = zıt).
    private const double MaxDistance = 0.75;

    private readonly IDocumentSource _documentSource;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly IKnowledgeStore _knowledgeStore;

    public KnowledgeService(IDocumentSource documentSource,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IKnowledgeStore knowledgeStore)
    {
        _documentSource = documentSource;
        _embeddingGenerator = embeddingGenerator;
        _knowledgeStore = knowledgeStore;
    }

    public async Task<Result<int>> RebuildIndexAsync(CancellationToken cancellationToken = default)
    {
        var documents = await _documentSource.GetDocumentsAsync(cancellationToken);

        // 1. Split every document into chunks. / 1. Her belgeyi parçalara böl.
        var pieces = new List<(string Source, string Content)>();
        foreach (var document in documents)
        {
            foreach (var chunk in SplitIntoChunks(document.Text))
            {
                pieces.Add((document.Name, chunk));
            }
        }

        if (pieces.Count == 0)
        {
            return Result<int>.Failure("No documents found to index.");
        }

        try
        {
            // 2. One call creates embeddings for all chunks (same order).
            // 2. Tek çağrı bütün parçaların embedding'ini üretir (aynı sırayla).
            var embeddings = await _embeddingGenerator.GenerateAsync(pieces.Select(p => p.Content), cancellationToken: cancellationToken);

            var knowledgeChunks = new List<KnowledgeChunk>();
            for (int i = 0; i < pieces.Count; i++)
            {
                knowledgeChunks.Add(new KnowledgeChunk(pieces[i].Source, pieces[i].Content, embeddings[i].Vector));
            }

            // 3. Save to the vector database. / 3. Vektör veritabanına kaydet.
            await _knowledgeStore.ReplaceAllAsync(knowledgeChunks, cancellationToken);
            return Result<int>.Success(knowledgeChunks.Count);
        }
        catch (HttpRequestException)
        {
            return Result<int>.Failure("The embedding model is not reachable. Is Ollama running?");
        }
        catch (DbException)
        {
            return Result<int>.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    public async Task<IReadOnlyList<KnowledgeSearchResult>> SearchAsync(string question, CancellationToken cancellationToken = default)
    {
        // The question must be turned into a vector with the SAME model as the documents.
        // Soru, belgelerle AYNI modelle vektöre çevrilmeli.
        var queryEmbedding = await _embeddingGenerator.GenerateVectorAsync(question, cancellationToken: cancellationToken);
        var results = await _knowledgeStore.SearchAsync(queryEmbedding, TopResults, cancellationToken);

        // Drop chunks that are too far: better "not found" than a wrong context.
        // Çok uzak parçaları at: yanlış bağlamdansa "bulunamadı" daha iyi.
        return results.Where(r => r.Distance <= MaxDistance).ToList();
    }

    /// <summary>
    /// Splits a markdown document by "## " headings. Each section becomes one chunk.
    /// Markdown belgeyi "## " başlıklarına göre böler. Her bölüm bir parça olur.
    /// </summary>
    private static List<string> SplitIntoChunks(string text)
    {
        var chunks = new List<string>();
        string title = string.Empty;
        var current = new List<string>();

        foreach (var line in text.Split('\n'))
        {
            var trimmed = line.TrimEnd('\r');

            // "# " is the document title; it is added to every chunk.
            // "# " belge başlığıdır; her parçanın başına eklenir.
            if (trimmed.StartsWith("# "))
            {
                title = trimmed.Substring(2).Trim();
                continue;
            }

            // A new section starts: save the previous one.
            // Yeni bölüm başlıyor: öncekini kaydet.
            if (trimmed.StartsWith("## "))
            {
                AddChunk(chunks, title, current);
                current.Clear();
            }

            current.Add(trimmed);
        }

        AddChunk(chunks, title, current);
        return chunks;
    }

    private static void AddChunk(List<string> chunks, string title, List<string> lines)
    {
        var body = string.Join('\n', lines).Trim();
        if (body.Length == 0)
        {
            return;
        }

        chunks.Add(title.Length > 0 ? $"{title}\n{body}" : body);
    }
}
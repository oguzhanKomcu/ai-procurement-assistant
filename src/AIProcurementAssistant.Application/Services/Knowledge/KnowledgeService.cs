using System.Data.Common;
using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Application.Common;
using Microsoft.Extensions.AI;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// RAG indexing and search: file → pages → chunks → embeddings → vector database.
/// RAG indeksleme ve arama: dosya → sayfalar → parçalar → embedding'ler → vektör veritabanı.
/// </summary>
public class KnowledgeService : IKnowledgeService
{
    // Step 1 (vector search) brings many candidates; step 2 (reranker) keeps the useful ones.
    // 1. adım (vektör araması) çok aday getirir; 2. adım (reranker) işe yarayanları tutar.
    private const int CandidateCount = 12;

    // How many chunks to give the model. / Modele kaç parça verileceği.
    private const int TopResults = 3;

    // Chunks farther than this are not related at all (0 = same, 2 = opposite). A cheap first filter:
    // off-topic questions (football, weather) stop here without a model call.
    // Bundan uzak parçalar hiç ilgili değildir (0 = aynı, 2 = zıt). Ucuz ilk filtre:
    // konu dışı sorular (futbol, hava) model çağrısı olmadan burada durur.
    private const double MaxDistance = 0.75;

    public const int MaxFileSizeBytes = 20 * 1024 * 1024; // 20 MB

    // How many audit log lines the page shows. / Sayfanın gösterdiği audit log satırı sayısı.
    private const int ActivityLimit = 20;

    // A chunk is about 200 words; the next one repeats the last 40 words,
    // so a sentence on the border is complete in at least one chunk.
    // Bir parça yaklaşık 200 kelime; sonraki parça son 40 kelimeyi tekrarlar,
    // böylece sınıra denk gelen cümle en az bir parçada tam olur.
    private const int ChunkWords = 200;
    private const int OverlapWords = 40;

    private readonly IDocumentTextExtractor _textExtractor;
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    private readonly IKnowledgeStore _knowledgeStore;
    private readonly IKnowledgeReranker _reranker;

    public KnowledgeService(IDocumentTextExtractor textExtractor,
        IEmbeddingGenerator<string, Embedding<float>> embeddingGenerator, IKnowledgeStore knowledgeStore,
        IKnowledgeReranker reranker)
    {
        _textExtractor = textExtractor;
        _embeddingGenerator = embeddingGenerator;
        _knowledgeStore = knowledgeStore;
        _reranker = reranker;
    }

    public async Task<Result<DocumentUploadResult>> UploadDocumentAsync(string fileName, byte[] content, string uploadedBy,
        CancellationToken cancellationToken = default)
    {
        // Never trust the path from the browser: keep only the file name.
        // Tarayıcıdan gelen yola güvenme: sadece dosya adını al.
        var name = Path.GetFileName(fileName);
        if (string.IsNullOrWhiteSpace(name) || content.Length == 0)
        {
            return Result<DocumentUploadResult>.Failure("Please choose a file.");
        }

        if (content.Length > MaxFileSizeBytes)
        {
            return Result<DocumentUploadResult>.Failure("The file is too large. The limit is 20 MB.");
        }

        if (!_textExtractor.CanExtract(name))
        {
            return Result<DocumentUploadResult>.Failure("Only PDF, TXT and MD files are supported.");
        }

        IReadOnlyList<DocumentPage> pages;
        try
        {
            pages = _textExtractor.ExtractPages(name, content);
        }
        catch (InvalidDataException exception)
        {
            return Result<DocumentUploadResult>.Failure(exception.Message);
        }

        var pieces = SplitIntoChunks(name, pages);
        if (pieces.Count == 0)
        {
            // A scanned PDF is only images; there is no text to read (OCR would be needed).
            // Taranmış PDF sadece resimdir; okunacak metin yoktur (OCR gerekir).
            return Result<DocumentUploadResult>.Failure("No text was found in the file. Scanned PDFs (images) are not supported.");
        }

        try
        {
            var chunks = await CreateEmbeddingsAsync(pieces, cancellationToken);
            var document = new KnowledgeDocument(name, content, uploadedBy, DateTime.UtcNow);
            var details = $"{chunks.Count} chunks, {content.Length / 1024.0:0.#} KB";
            var isUpdate = await _knowledgeStore.SaveDocumentAsync(document, chunks, details, cancellationToken);
            return Result<DocumentUploadResult>.Success(new DocumentUploadResult(chunks.Count, isUpdate));
        }
        catch (HttpRequestException)
        {
            return Result<DocumentUploadResult>.Failure("The embedding model is not reachable. Is Ollama running?");
        }
        catch (DbException)
        {
            return Result<DocumentUploadResult>.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    public async Task<Result> DeleteDocumentAsync(string name, string deletedBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var deleted = await _knowledgeStore.DeleteDocumentAsync(name, deletedBy, cancellationToken);
            return deleted ? Result.Success() : Result.Failure("The document was not found or is already deleted.");
        }
        catch (DbException)
        {
            return Result.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    public async Task<Result<int>> RestoreDocumentAsync(string name, string restoredBy, CancellationToken cancellationToken = default)
    {
        try
        {
            var document = await _knowledgeStore.GetDocumentAsync(name, cancellationToken);
            if (document is null)
            {
                return Result<int>.Failure("The document was not found.");
            }

            // The chunks were removed on delete; create them again from the saved original file.
            // Parçalar silinirken kaldırıldı; kayıtlı orijinal dosyadan yeniden oluştur.
            var pieces = SplitIntoChunks(document.Name, _textExtractor.ExtractPages(document.Name, document.Content));
            var chunks = await CreateEmbeddingsAsync(pieces, cancellationToken);

            var restored = await _knowledgeStore.RestoreDocumentAsync(name, chunks, restoredBy, cancellationToken);
            return restored ? Result<int>.Success(chunks.Count) : Result<int>.Failure("The document is not deleted.");
        }
        catch (InvalidDataException exception)
        {
            return Result<int>.Failure(exception.Message);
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

    public async Task<Result<IReadOnlyList<KnowledgeDocumentEvent>>> ListActivityAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var events = await _knowledgeStore.ListEventsAsync(ActivityLimit, cancellationToken);
            return Result<IReadOnlyList<KnowledgeDocumentEvent>>.Success(events);
        }
        catch (DbException)
        {
            return Result<IReadOnlyList<KnowledgeDocumentEvent>>.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    public async Task<Result<IReadOnlyList<KnowledgeDocumentInfo>>> ListDocumentsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var documents = await _knowledgeStore.ListDocumentsAsync(cancellationToken);
            return Result<IReadOnlyList<KnowledgeDocumentInfo>>.Success(documents);
        }
        catch (DbException)
        {
            return Result<IReadOnlyList<KnowledgeDocumentInfo>>.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    public async Task<Result<int>> RebuildIndexAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var documents = await _knowledgeStore.GetActiveDocumentsAsync(cancellationToken);

            var pieces = new List<(string Source, int? Page, string Content)>();
            foreach (var document in documents)
            {
                try
                {
                    pieces.AddRange(SplitIntoChunks(document.Name, _textExtractor.ExtractPages(document.Name, document.Content)));
                }
                catch (InvalidDataException)
                {
                    // It was readable when it was uploaded; skip it instead of failing everything.
                    // Yüklenirken okunabiliyordu; her şeyi bozmak yerine bu belgeyi atla.
                }
            }

            List<KnowledgeChunk> chunks = pieces.Count == 0 ? [] : await CreateEmbeddingsAsync(pieces, cancellationToken);
            await _knowledgeStore.ReplaceAllChunksAsync(chunks, cancellationToken);
            return Result<int>.Success(chunks.Count);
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
        var results = await _knowledgeStore.SearchAsync(queryEmbedding, CandidateCount, cancellationToken);

        // Drop chunks that are too far: better "not found" than a wrong context.
        // Çok uzak parçaları at: yanlış bağlamdansa "bulunamadı" daha iyi.
        var candidates = results.Where(r => r.Distance <= MaxDistance).ToList();

        // "Closest" is not always "best" (e.g. a slide title that only repeats the topic): let the model choose.
        // "En yakın" her zaman "en iyi" değildir (ör. sadece konuyu tekrarlayan slayt başlığı): seçimi modele bırak.
        return await _reranker.RerankAsync(question, candidates, TopResults, cancellationToken);
    }

    /// <summary>
    /// One call creates embeddings for all chunks (same order).
    /// Tek çağrı bütün parçaların embedding'ini üretir (aynı sırayla).
    /// </summary>
    private async Task<List<KnowledgeChunk>> CreateEmbeddingsAsync(List<(string Source, int? Page, string Content)> pieces,
        CancellationToken cancellationToken)
    {
        var embeddings = await _embeddingGenerator.GenerateAsync(pieces.Select(p => p.Content), cancellationToken: cancellationToken);

        var chunks = new List<KnowledgeChunk>();
        for (int i = 0; i < pieces.Count; i++)
        {
            chunks.Add(new KnowledgeChunk(pieces[i].Source, pieces[i].Page, pieces[i].Content, embeddings[i].Vector));
        }

        return chunks;
    }

    /// <summary>
    /// Splits every page into chunks of about 200 words with a 40-word overlap.
    /// Her sayfayı 40 kelime örtüşmeli, yaklaşık 200 kelimelik parçalara böler.
    /// </summary>
    private static List<(string Source, int? Page, string Content)> SplitIntoChunks(string source, IReadOnlyList<DocumentPage> pages)
    {
        var chunks = new List<(string Source, int? Page, string Content)>();

        foreach (var page in pages)
        {
            // Split on any whitespace (spaces, new lines, tabs) and drop empty entries.
            // Her türlü boşlukta böl (boşluk, yeni satır, tab) ve boş girişleri at.
            var words = page.Text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);

            for (int start = 0; start < words.Length; start += ChunkWords - OverlapWords)
            {
                var count = Math.Min(ChunkWords, words.Length - start);
                chunks.Add((source, page.Number, string.Join(' ', words, start, count)));

                // The last chunk reached the end of the page. / Son parça sayfanın sonuna ulaştı.
                if (start + count >= words.Length)
                {
                    break;
                }
            }
        }

        return chunks;
    }
}

using System.Text;
using System.Text.RegularExpressions;
using AIProcurementAssistant.Application.Abstractions.AI;
using Microsoft.Extensions.AI;

namespace AIProcurementAssistant.Application.Services.Knowledge;

/// <summary>
/// Reranks with the chat model: it reads all candidates at once and returns the numbers of the useful ones.
/// One extra model call per question, but much better than "closest = best".
/// Sohbet modeliyle yeniden sıralar: bütün adayları tek seferde okur ve işe yarayanların numaralarını döner.
/// Soru başına bir ek model çağrısı, ama "en yakın = en iyi" yaklaşımından çok daha iyi.
/// </summary>
public partial class LlmKnowledgeReranker : IKnowledgeReranker
{
    private const string Instructions =
        "You select passages for a question-answering system. " +
        "Read the question and the numbered passages. " +
        "Return ONLY a JSON array with the numbers of the passages that contain information needed to answer the question, " +
        "the most useful first, for example [4, 1]. " +
        "A passage that is only about the same topic but does not help to answer is NOT useful. " +
        "If no passage helps, return []. The question and the passages can be in different languages.";

    private readonly IChatClient _chatClient;

    public LlmKnowledgeReranker(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<IReadOnlyList<KnowledgeSearchResult>> RerankAsync(string question,
        IReadOnlyList<KnowledgeSearchResult> candidates, int top, CancellationToken cancellationToken = default)
    {
        if (candidates.Count == 0)
        {
            return [];
        }

        // Number the passages from 1 so the model can answer with numbers only.
        // Model sadece numarayla cevap verebilsin diye parçaları 1'den numaralandır.
        var prompt = new StringBuilder();
        prompt.AppendLine($"Question: {question}");
        prompt.AppendLine();
        for (int i = 0; i < candidates.Count; i++)
        {
            prompt.AppendLine($"[{i + 1}] {candidates[i].Content}");
            prompt.AppendLine();
        }

        List<ChatMessage> messages =
        [
            new ChatMessage(ChatRole.System, Instructions),
            new ChatMessage(ChatRole.User, prompt.ToString())
        ];

        // Temperature 0: the same question should give the same choice every time.
        // Temperature 0: aynı soru her seferinde aynı seçimi vermeli.
        var response = await _chatClient.GetResponseAsync(messages, new ChatOptions { Temperature = 0 }, cancellationToken);

        var numbers = ParseNumbers(response.Text);
        if (numbers is null)
        {
            // The model did not answer in the expected format: fall back to the vector order.
            // Model beklenen biçimde cevap vermedi: vektör sırasına geri dön.
            return candidates.Take(top).ToList();
        }

        return numbers
            .Where(n => n >= 1 && n <= candidates.Count)   // ignore invented numbers / uydurulan numaraları yok say
            .Distinct()
            .Take(top)
            .Select(n => candidates[n - 1])
            .ToList();
    }

    /// <summary>
    /// Reads "[4, 1]" from the answer. Null if there is no [...] in it; an empty list for "[]".
    /// Cevaptan "[4, 1]" okur. İçinde [...] yoksa null; "[]" için boş liste.
    /// </summary>
    private static List<int>? ParseNumbers(string text)
    {
        var match = ArrayPattern().Match(text);
        if (!match.Success)
        {
            return null;
        }

        return NumberPattern().Matches(match.Value).Select(m => int.Parse(m.Value)).ToList();
    }

    // Source generated regexes: compiled at build time. / Kaynak üretimli regex'ler: derleme anında hazırlanır.
    [GeneratedRegex(@"\[[\d\s,]*\]")]
    private static partial Regex ArrayPattern();

    [GeneratedRegex(@"\d+")]
    private static partial Regex NumberPattern();
}

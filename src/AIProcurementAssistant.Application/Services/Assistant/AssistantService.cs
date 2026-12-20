using System.Data.Common;
using System.Text;
using AIProcurementAssistant.Application.Abstractions.AI;
using AIProcurementAssistant.Application.Common;
using AIProcurementAssistant.Application.Services.Knowledge;
using Microsoft.Extensions.AI;

namespace AIProcurementAssistant.Application.Services.Assistant;

/// <summary>
/// Answers questions from the company documents (RAG).
/// Soruları şirket belgelerinden cevaplar (RAG).
/// </summary>
public class AssistantService : IAssistantService
{
    // "ONLY with the context" = grounding: the model must not invent answers.
    // "SADECE bağlamla" = grounding: model cevap uydurmamalı.
    private const string SystemPrompt =
        "You are a procurement assistant for a company. " +
        "Answer ONLY with the information in the context below. " +
        "If the context does not contain the answer, say that you could not find it in the company documents. " +
        "Answer briefly, in the same language as the question.";

    private const string NotFoundAnswer = "I could not find this in the company documents.";

    private readonly IChatClient _chatClient;
    private readonly IKnowledgeService _knowledgeService;

    public AssistantService(IChatClient chatClient, IKnowledgeService knowledgeService)
    {
        _chatClient = chatClient;
        _knowledgeService = knowledgeService;
    }

    public async Task<Result<AssistantAnswer>> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Result<AssistantAnswer>.Failure("Please write a question.");
        }

        try
        {
            // 1. Retrieval: find the closest chunks. / En yakın parçaları bul.
            var results = await _knowledgeService.SearchAsync(question, cancellationToken);

            // Nothing close enough: do not even ask the model (no hallucination).
            // Yeterince yakın bir şey yok: modele hiç sorma (uydurma olmaz).
            if (results.Count == 0)
            {
                return Result<AssistantAnswer>.Success(new AssistantAnswer(NotFoundAnswer, []));
            }

            // 2. Augmentation: put the chunks into the prompt. / Parçaları prompt'a koy.
            var context = new StringBuilder();
            foreach (var result in results)
            {
                context.AppendLine($"[Source: {FormatSource(result)}]");
                context.AppendLine(result.Content);
                context.AppendLine();
            }

            List<ChatMessage> messages =
            [
                new ChatMessage(ChatRole.System, $"{SystemPrompt}\n\nContext:\n{context}"),
                new ChatMessage(ChatRole.User, question)
            ];

            // 3. Generation: the model writes the answer from the context.
            // Model cevabı bağlamdan yazar.
            var response = await _chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);
            var sources = results.Select(FormatSource).Distinct().ToList();
            return Result<AssistantAnswer>.Success(new AssistantAnswer(response.Text, sources));
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Result<AssistantAnswer>.Failure("The AI model took too long to answer. Please try again.");
        }
        catch (HttpRequestException)
        {
            return Result<AssistantAnswer>.Failure("The AI model is not reachable. Is Ollama running?");
        }
        catch (DbException)
        {
            return Result<AssistantAnswer>.Failure("The knowledge base is not reachable. Is PostgreSQL running?");
        }
    }

    /// <summary>
    /// "contract.pdf (p. 3)" for PDFs, only the name for files without pages.
    /// PDF'ler için "contract.pdf (p. 3)", sayfası olmayan dosyalarda sadece ad.
    /// </summary>
    private static string FormatSource(KnowledgeSearchResult result)
    {
        return result.Page is null ? result.Source : $"{result.Source} (p. {result.Page})";
    }
}
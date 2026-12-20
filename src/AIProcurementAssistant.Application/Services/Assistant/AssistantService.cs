using AIProcurementAssistant.Application.Common;
using Microsoft.Extensions.AI;

namespace AIProcurementAssistant.Application.Services.Assistant;

public class AssistantService : IAssistantService
{
    private readonly IChatClient _chatClient;
    public AssistantService( IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    private const string SystemPrompt = "You are a procurement assistant for a company. Answer briefly and clearly. If you do not know, say so.";

    public async Task<Result<string>> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return Result<string>.Failure("Please write a question.");
        }

        List<ChatMessage> messages = new List<ChatMessage>
    {
        new ChatMessage(ChatRole.System, SystemPrompt),
        new ChatMessage(ChatRole.User, question)
    };

        try
        {
            var response = await _chatClient.GetResponseAsync(messages, cancellationToken: cancellationToken);
            return Result<string>.Success(response.Text);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Timed out (not cancelled by the user). / Zaman aşımı (kullanıcı iptal etmedi).
            return Result<string>.Failure("The AI model took too long to answer. Please try again.");
        }
        catch (HttpRequestException)
        {
            // Ollama is not running or not reachable. / Ollama çalışmıyor veya ulaşılamıyor.
            return Result<string>.Failure("The AI model is not reachable. Is Ollama running?");
        }
    }
}

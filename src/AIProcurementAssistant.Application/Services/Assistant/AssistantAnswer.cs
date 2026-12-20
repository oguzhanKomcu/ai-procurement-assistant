namespace AIProcurementAssistant.Application.Services.Assistant;

/// <summary>
/// The model's answer and the documents it used.
/// Modelin cevabı ve kullandığı belgeler.
/// </summary>
public record AssistantAnswer(string Text, IReadOnlyList<string> Sources);
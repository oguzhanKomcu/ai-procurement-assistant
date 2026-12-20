namespace AIProcurementAssistant.Application.Abstractions.AI;

/// <summary>
/// The text of one page. Number is null for files without pages (txt, md).
/// Bir sayfanın metni. Sayfası olmayan dosyalarda (txt, md) Number null olur.
/// </summary>
public record DocumentPage(int? Number, string Text);

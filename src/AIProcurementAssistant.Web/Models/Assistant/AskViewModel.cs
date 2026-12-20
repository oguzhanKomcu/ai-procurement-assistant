using System.ComponentModel.DataAnnotations;

namespace AIProcurementAssistant.Web.Models.Assistant;

/// <summary>
/// The question form on the assistant page and the answer to show.
/// Asistan sayfasındaki soru formu ve gösterilecek cevap.
/// </summary>
public class AskViewModel
{
    /// <summary>
    /// The user's question. Comes from the form.
    /// Kullanıcının sorusu. Formdan gelir.
    /// </summary>
    [Required(ErrorMessage = "Please write a question.")]
    [StringLength(1000)]
    public string Question { get; set; } = string.Empty;

    /// <summary>
    /// The model's answer. Null until a question is asked.
    /// Modelin cevabı. Soru sorulana kadar null.
    /// </summary>
    public string? Answer { get; set; }

    /// <summary>
    /// Documents used for the answer. / Cevapta kullanılan belgeler.
    /// </summary>
    public IReadOnlyList<string> Sources { get; set; } = [];
}
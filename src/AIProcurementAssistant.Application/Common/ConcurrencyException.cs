namespace AIProcurementAssistant.Application.Common;


/// <summary>
/// Thrown when the record was changed by someone else.
/// Kayıt başka biri tarafından değiştirildiğinde fırlatılır.
/// </summary>
public class ConcurrencyException : Exception
{
    public ConcurrencyException(string message, Exception innerException)
    : base(message, innerException)
    {
    }

}

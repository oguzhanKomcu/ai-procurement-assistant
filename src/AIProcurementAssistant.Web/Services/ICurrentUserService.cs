namespace AIProcurementAssistant.Web.Services;

public interface ICurrentUserService
{
    string UserId { get; }

    /// <summary>
    /// True if the user is in the purchasing team (can manage the assistant's documents).
    /// Kullanıcı satın alma ekibindeyse true (asistanın belgelerini yönetebilir).
    /// </summary>
    bool IsPurchasing { get; }
}

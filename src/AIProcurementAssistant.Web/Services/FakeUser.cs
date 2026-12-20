namespace AIProcurementAssistant.Web.Services;

/// <summary>
/// A demo user that can be picked from the navbar until real login exists. IsPurchasing = member of the purchasing team.
/// Gerçek giriş gelene kadar menüden seçilebilen demo kullanıcı. IsPurchasing = satın alma ekibinin üyesi.
/// </summary>
public record FakeUser(string Id, string DisplayName, bool IsPurchasing);

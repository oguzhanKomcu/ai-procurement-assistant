namespace AIProcurementAssistant.Web.Services;

/// <summary>
/// A demo user that can be picked from the navbar until real login exists.
/// Gerçek giriş gelene kadar menüden seçilebilen demo kullanıcı.
/// </summary>
public record FakeUser(string Id, string DisplayName);

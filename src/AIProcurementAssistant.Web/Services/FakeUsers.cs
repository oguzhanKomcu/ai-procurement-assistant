namespace AIProcurementAssistant.Web.Services;

/// <summary>
/// The demo users. Ids match the seed data. Replaced by Identity later.
/// Demo kullanıcılar. Id'ler seed verisiyle aynı. İleride Identity ile değişecek.
/// </summary>
public static class FakeUsers
{
    /// <summary>
    /// Used when no user is chosen yet.
    /// Henüz kullanıcı seçilmediyse kullanılır.
    /// </summary>
    public const string DefaultUserId = "ayse";

    public static readonly IReadOnlyList<FakeUser> All =
    [
        new("ayse", "Ayşe (Employee)", IsPurchasing: false),
        new("mehmet", "Mehmet (Department Manager)", IsPurchasing: false),
        new("zeynep", "Zeynep (Buyer)", IsPurchasing: true),
        new("selin", "Selin (Purchasing Manager)", IsPurchasing: true)
    ];

    /// <summary>
    /// True if the id belongs to a demo user.
    /// Id bir demo kullanıcıya aitse true.
    /// </summary>
    public static bool Exists(string userId)
    {
        return All.Any(u => u.Id == userId);
    }
}

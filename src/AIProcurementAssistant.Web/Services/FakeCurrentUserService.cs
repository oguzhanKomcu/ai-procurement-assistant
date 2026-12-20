namespace AIProcurementAssistant.Web.Services;

/// <summary>
/// Reads the demo user from a cookie. Falls back to Ayşe. Replaced by Identity later.
/// Demo kullanıcıyı cookie'den okur. Yoksa Ayşe kabul edilir. İleride Identity ile değişecek.
/// </summary>
public class FakeCurrentUserService : ICurrentUserService
{
    public const string CookieName = "FakeUser";

    private readonly IHttpContextAccessor _httpContextAccessor;

    public FakeCurrentUserService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string UserId
    {
        get
        {
            var userId = _httpContextAccessor.HttpContext?.Request.Cookies[CookieName];

            // A cookie can be edited by hand, so only accept known users.
            // Cookie elle değiştirilebilir; sadece bilinen kullanıcıları kabul et.
            if (userId is not null && FakeUsers.Exists(userId))
            {
                return userId;
            }

            return FakeUsers.DefaultUserId;
        }
    }

    public bool IsPurchasing => FakeUsers.All.First(u => u.Id == UserId).IsPurchasing;
}

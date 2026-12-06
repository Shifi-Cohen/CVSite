using Microsoft.Extensions.Caching.Memory;

namespace CVSite.Service;

// Decorator: עוטף את GitHubService ומוסיף Cache ל-GetPortfolio
public class CachedGitHubService : IGitHubService
{
    private const string PortfolioKey = "portfolio";

    private readonly IGitHubService _gitHubService;
    private readonly IGitHubActivityService _activityService;
    private readonly IMemoryCache _cache;

    public CachedGitHubService(IGitHubService gitHubService, IGitHubActivityService activityService, IMemoryCache cache)
    {
        _gitHubService = gitHubService;
        _activityService = activityService;
        _cache = cache;
    }

    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var lastActivity = await _activityService.GetLastActivityDate();

        // אם לא הייתה פעילות חדשה מאז השמירה - מחזירים מה-Cache
        if (_cache.TryGetValue(PortfolioKey, out CachedPortfolio? cached) && cached!.LastActivity == lastActivity)
            return cached.Repositories;

        // אחרת - שולפים מחדש ושומרים יחד עם תאריך הפעילות
        var portfolio = await _gitHubService.GetPortfolio();
        _cache.Set(PortfolioKey, new CachedPortfolio(portfolio, lastActivity));
        return portfolio;
    }

    // חיפוש לא נשמר ב-Cache - מעבירים הלאה
    public Task<List<RepositoryInfo>> SearchRepositories(string? name, string? language, string? userName)
        => _gitHubService.SearchRepositories(name, language, userName);

    // מה ששומרים ב-Cache: הנתונים + תאריך הפעילות שבו נשלפו
    private record CachedPortfolio(List<RepositoryInfo> Repositories, DateTimeOffset? LastActivity);
}

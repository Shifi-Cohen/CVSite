using Microsoft.Extensions.Options;
using Octokit;

namespace CVSite.Service;

public class GitHubService : IGitHubService, IGitHubActivityService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;

    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;
        _client = new GitHubClient(new ProductHeaderValue("cv-site"))
        {
            Credentials = new Credentials(_options.Token) // הזדהות עם הטוקן
        };
    }

    // תיק העבודות: כל ה-repositories של המשתמש עם פרטים מלאים
    public async Task<List<RepositoryInfo>> GetPortfolio()
    {
        var repos = await _client.Repository.GetAllForUser(_options.UserName);
        var result = new List<RepositoryInfo>();

        foreach (var repo in repos)
        {
            var languages = await _client.Repository.GetAllLanguages(repo.Id);
            var pulls = await _client.PullRequest.GetAllForRepository(
                repo.Id, new PullRequestRequest { State = ItemStateFilter.All });

            var info = ToRepositoryInfo(repo);
            info.Languages = languages.Select(l => l.Name).ToList();
            info.PullRequests = pulls.Count;
            result.Add(info);
        }

        return result;
    }

    // חיפוש ב-repositories ציבוריים. כל הפרמטרים אופציונליים, אבל צריך לפחות אחד
    public async Task<List<RepositoryInfo>> SearchRepositories(string? name, string? language, string? userName)
    {
        if (string.IsNullOrEmpty(name) && string.IsNullOrEmpty(language) && string.IsNullOrEmpty(userName))
            throw new ArgumentException("יש לשלוח לפחות פרמטר חיפוש אחד");

        // Octokit לא מקבל שם ריק, לכן בלי שם יוצרים בקשה בלי מילת חיפוש
        var request = string.IsNullOrEmpty(name)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(name);

        if (!string.IsNullOrEmpty(language))
            request.Language = ParseLanguage(language);

        if (!string.IsNullOrEmpty(userName))
            request.User = userName;

        var result = await _client.Search.SearchRepo(request);
        return result.Items.Select(ToRepositoryInfo).ToList();
    }

    // התאריך של הפעולה האחרונה של המשתמש ב-GitHub (push, יצירת repo וכו')
    public async Task<DateTimeOffset?> GetLastActivityDate()
    {
        var events = await _client.Activity.Events.GetAllUserPerformed(
            _options.UserName, new ApiOptions { PageSize = 1, PageCount = 1 });

        return events.FirstOrDefault()?.CreatedAt;
    }

    // ממיר שם שפה ל-enum של Octokit. מקבל גם כתיב רגיל כמו "C#" או "C++"
    private static Language ParseLanguage(string language)
    {
        var normalized = language.Replace("#", "Sharp").Replace("++", "PlusPlus");

        if (!Enum.TryParse<Language>(normalized, true, out var result))
            throw new ArgumentException($"השפה '{language}' לא מוכרת");

        return result;
    }

    // המרה מהאובייקט של Octokit לאובייקט שלנו
    private static RepositoryInfo ToRepositoryInfo(Repository repo)
    {
        return new RepositoryInfo
        {
            Name = repo.Name,
            Description = repo.Description,
            Languages = repo.Language == null ? new() : new() { repo.Language },
            LastCommit = repo.PushedAt, // מועד ה-push האחרון ל-repo, משמש כמועד ה-commit האחרון
            Stars = repo.StargazersCount,
            RepoUrl = repo.HtmlUrl,
            SiteUrl = repo.Homepage
        };
    }
}

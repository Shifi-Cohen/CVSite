namespace CVSite.Service;

// המידע שנחזיר על כל repository
public class RepositoryInfo
{
    public string Name { get; set; } = "";
    public string? Description { get; set; }
    public List<string> Languages { get; set; } = new();
    public DateTimeOffset? LastCommit { get; set; }
    public int Stars { get; set; }
    public int PullRequests { get; set; }
    public string RepoUrl { get; set; } = "";
    public string? SiteUrl { get; set; }
}

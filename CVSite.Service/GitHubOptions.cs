namespace CVSite.Service;

// ההגדרות מגיעות מ-User Secrets דרך Options Pattern
public class GitHubOptions
{
    public string UserName { get; set; } = "";
    public string Token { get; set; } = "";
}

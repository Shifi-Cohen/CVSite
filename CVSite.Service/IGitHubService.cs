namespace CVSite.Service;

public interface IGitHubService
{
    Task<List<RepositoryInfo>> GetPortfolio();
    Task<List<RepositoryInfo>> SearchRepositories(string? name, string? language, string? userName);
}

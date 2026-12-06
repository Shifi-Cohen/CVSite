using CVSite.Service;
using Microsoft.AspNetCore.Mvc;

namespace CVSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    // GET api/github/portfolio
    [HttpGet("portfolio")]
    public async Task<ActionResult<List<RepositoryInfo>>> GetPortfolio()
    {
        return Ok(await _gitHubService.GetPortfolio());
    }

    // GET api/github/search?name=...&language=...&userName=...
    [HttpGet("search")]
    public async Task<ActionResult<List<RepositoryInfo>>> SearchRepositories(
        string? name, string? language, string? userName)
    {
        return Ok(await _gitHubService.SearchRepositories(name, language, userName));
    }
}

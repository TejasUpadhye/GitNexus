using GitHubConnector.Models;

namespace GitHubConnector.Services.Interfaces
{
    public interface IGitHubService
    {
        Task<List<GitHubRepo>> GetRepositories(string username);
        Task<List<GitHubIssue>> GetIssues(string owner, string repo);
        Task<string> CreateIssue(CreateIssueRequest request);
    }
}
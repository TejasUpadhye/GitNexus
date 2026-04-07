using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using GitHubConnector.Models;
using GitHubConnector.Services.Interfaces;

namespace GitHubConnector.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public GitHubService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;

            var token = _config["GitHub:Token"];

            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("GitHubConnectorApp");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<List<GitHubRepo>> GetRepositories(string username)
        {
            var response = await _httpClient.GetAsync($"users/{username}/repos");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to fetch repositories");

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<GitHubRepo>>(content);
        }

        public async Task<List<GitHubIssue>> GetIssues(string owner, string repo)
        {
            var response = await _httpClient.GetAsync($"repos/{owner}/{repo}/issues");

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to fetch issues");

            var content = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<GitHubIssue>>(content);
        }

        public async Task<string> CreateIssue(CreateIssueRequest request)
        {
            var payload = new
            {
                title = request.Title,
                body = request.Body
            };

            var json = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync(
                $"repos/{request.Owner}/{request.Repo}/issues",
                json
            );

            if (!response.IsSuccessStatusCode)
                throw new Exception("Failed to create issue");

            return "Issue created successfully";
        }
    }
}
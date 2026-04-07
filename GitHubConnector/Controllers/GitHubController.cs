using Microsoft.AspNetCore.Mvc;
using GitHubConnector.Services.Interfaces;
using GitHubConnector.Models;

namespace GitHubConnector.Controllers
{
    [ApiController]
    [Route("api/github")]
    public class GitHubController : ControllerBase
    {
        private readonly IGitHubService _service;

        public GitHubController(IGitHubService service)
        {
            _service = service;
        }

        // 🔹 Get Repositories
        [HttpGet("repos/{username}")]
        public async Task<IActionResult> GetRepos(string username)
        {
            try
            {
                var data = await _service.GetRepositories(username);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 🔹 Get Issues
        [HttpGet("issues")]
        public async Task<IActionResult> GetIssues(string owner, string repo)
        {
            try
            {
                var data = await _service.GetIssues(owner, repo);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // 🔹 Create Issue
        [HttpPost("create-issue")]
        public async Task<IActionResult> CreateIssue([FromBody] CreateIssueRequest request)
        {
            try
            {
                var result = await _service.CreateIssue(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
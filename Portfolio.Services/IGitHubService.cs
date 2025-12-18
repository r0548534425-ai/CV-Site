using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Octokit;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public interface IGitHubService
    {
        Task<List<PortfolioItem>> GetPortfolioAsync();
        Task<List<Repository>> SearchRepositoriesAsync(string? repoName, string? language, string? user);
    }
}
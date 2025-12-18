using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Options;
using Octokit;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly GitHubSettings _settings;

        public GitHubService(IOptions<GitHubSettings> options)
        {
            _settings = options.Value;
            // חיבור ל-GitHub עם הטוקן
            _client = new GitHubClient(new ProductHeaderValue("MyPortfolioApp"));
            _client.Credentials = new Credentials(_settings.Token);
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            // שליפת כל הפרויקטים שלך
            var repos = await _client.Repository.GetAllForUser(_settings.UserName);
            var portfolio = new List<PortfolioItem>();

            foreach (var repo in repos)
            {
                // שליפת שפות לכל פרויקט (קריאה נפרדת)
                var languages = await _client.Repository.GetAllLanguages(repo.Id);

                portfolio.Add(new PortfolioItem
                {
                    Name = repo.Name,
                    Stars = repo.StargazersCount,
                    LastCommit = repo.PushedAt?.DateTime,
                    Url = repo.HtmlUrl,
                    Languages = languages.Select(l => l.Name).ToList()
                });
            }
            return portfolio;
        }


        // קוד ב-Portfolio.Services/GitHubService.cs

        // הקוד ב-Portfolio.Services/GitHubService.cs

        public async Task<List<Repository>> SearchRepositoriesAsync(string? repoName, string? language, string? user)
        {
            // משתמשים ב-StringBuilder ליצירת מונח החיפוש (searchTerm) בצורה יעילה ומסודרת
            var searchBuilder = new System.Text.StringBuilder();

            // 1. הוספת שם הפרויקט (repoName)
            if (!string.IsNullOrEmpty(repoName))
            {
                searchBuilder.Append(repoName);
                searchBuilder.Append(" ");
            }

            // 2. הוספת סינון שפה כ-Qualifier (לצורך דירוג ב-GitHub)
            if (!string.IsNullOrEmpty(language))
            {
                // בדיקת enum תקינה
                if (System.Enum.TryParse(language, true, out Octokit.Language langEnum))
                {
                    searchBuilder.Append($"language:{language} ");
                }
            }

            // 3. הוספת סינון משתמש כ-Qualifier (לצורך סינון מחייב ב-GitHub)
            if (!string.IsNullOrEmpty(user))
            {
                searchBuilder.Append($"user:{user} ");
            }

            // ניקוי רווחים מיותרים והשגת מונח החיפוש הסופי
            string searchTerm = searchBuilder.ToString().Trim();

            // טיפול במקרה של מונח חיפוש ריק
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = "a";
            }

            var request = new SearchRepositoriesRequest(searchTerm);

            // ביצוע החיפוש
            var result = await _client.Search.SearchRepo(request);

            // **שלב חדש: סינון קשיח (Hard Filter) ב-C# על התוצאות שהתקבלו**
            var finalResults = result.Items.ToList();

            if (!string.IsNullOrEmpty(language))
            {
                // אם נשלח פרמטר שפה, אנו מסננים את הרשימה כדי להשאיר רק פרויקטים
                // ששדה השפה שלהם תואם בדיוק לפרמטר.
                finalResults = finalResults.Where(r =>
                    string.Equals(r.Language, language, System.StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            return finalResults;
        }
    }
}

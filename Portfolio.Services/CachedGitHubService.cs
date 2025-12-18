using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Octokit;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Portfolio.Services
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _innerService; // השירות האמיתי
        private readonly IMemoryCache _cache;
        private readonly GitHubClient _clientForCheck; // רק לבדיקת עדכונים
        private readonly string _myUserName;

        public CachedGitHubService(IGitHubService innerService, IMemoryCache cache, IOptions<GitHubSettings> options)
        {
            _innerService = innerService;
            _cache = cache;
            _myUserName = options.Value.UserName;

            // קליינט נפרד לבדיקת שינויים
            _clientForCheck = new GitHubClient(new ProductHeaderValue("CacheChecker"));
            _clientForCheck.Credentials = new Credentials(options.Value.Token);
        }

        public async Task<List<PortfolioItem>> GetPortfolioAsync()
        {
            string cacheKey = "MyPortfolioData";

            // 1. בדיקת האתגר: האם המשתמש עשה משהו חדש בגיטהאב?
            bool hasNewActivity = await CheckForUpdates();

            if (hasNewActivity)
            {
                // אם היה שינוי - מוחקים את הזיכרון הישן
                _cache.Remove(cacheKey);
            }

            // 2. מנסים לשלוף מה-Cache. אם אין שם כלום, מפעילים את השירות האמיתי
            return await _cache.GetOrCreateAsync(cacheKey, async entry =>
            {
                // שומרים בזיכרון לזמן ארוך (שעה), כי אנחנו סומכים על בדיקת העדכונים שלנו
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1);
                return await _innerService.GetPortfolioAsync();
            });
        }

        public Task<List<Repository>> SearchRepositoriesAsync(string repoName, string language, string user)
        {
            // בחיפוש אנחנו לא עושים Cache כי הפרמטרים משתנים תמיד
            return _innerService.SearchRepositoriesAsync(repoName, language, user);
        }

        // פונקציית עזר לבדיקת עדכונים
        private async Task<bool> CheckForUpdates()
        {
            // נשלוף את זמן הבדיקה האחרונה מהזיכרון
            var lastCheckTime = _cache.Get<DateTime?>("LastCheckTime") ?? DateTime.MinValue;

            // נשאל את גיטהאב: מה האירועים האחרונים של המשתמש?
            var events = await _clientForCheck.Activity.Events.GetAllUserPerformed(_myUserName);

            if (events.Count > 0)
            {
                var lastEventTime = events[0].CreatedAt.DateTime;

                // אם האירוע האחרון קרה אחרי הבדיקה האחרונה שלנו - סימן שיש חדש
                if (lastEventTime > lastCheckTime)
                {
                    _cache.Set("LastCheckTime", DateTime.UtcNow); // מעדכנים זמן בדיקה
                    return true;
                }
            }
            return false;
        }
    }
}
using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System.Net;

namespace AiDlBot.Modules.dlApi
{
    public class DlAuthService : IDlAuthService
    {
        private readonly HttpClient _client;
        private readonly CookieContainer _cookieContainer;
        private readonly IMemoryCache _cache;

        public DlAuthService(HttpClient client, CookieContainer cookieContainer, IMemoryCache cache)
        {
            _client = client;
            _cookieContainer = cookieContainer;
            _cache = cache;
        }

        public async Task<Cookie> LoginAsync(UserInfo userInfo)
        {
            if (_cache.TryGetValue("DLSID", out string? sessionId))
            {
                // тут будет логгер
                Console.WriteLine("LoginAsync error. DLSID already cached");
                return new Cookie("DLSID", sessionId ?? "");
            }

            string url1 = "https://dl.gsu.by/login.jsp";
            var formData1 = new Dictionary<string, string>
            {
                { "id", userInfo.Name },
                { "password", userInfo.Password }
            };

            string url2 = "https://dl.gsu.by/logon.asp";
            var formData2 = new Dictionary<string, string>
            {
                { "id", userInfo.Id },
                { "password", userInfo.Password },
                { "logon", "submit" }
            };

            var content1 = new FormUrlEncodedContent(formData1);
            var response1 = await _client.PostAsync(url1, content1);
            response1.EnsureSuccessStatusCode(); // response1 needed for get session

            var content2 = new FormUrlEncodedContent(formData2);
            var response2 = await _client.PostAsync(url2, content2);
            response2.EnsureSuccessStatusCode(); // response2 needed for get dlsid (dl ssession id)

            var uri = new Uri("https://dl.gsu.by");

            string ansValue = Uri.UnescapeDataString(
                _cookieContainer?.GetCookies(uri).Cast<Cookie>().FirstOrDefault(c => c.Name == "DLSID")?.Value ?? string.Empty
            );

            _cache.Set("DLSID", ansValue, TimeSpan.FromHours(12));

            return new Cookie("DLSID", ansValue);
        }

        
    }
}

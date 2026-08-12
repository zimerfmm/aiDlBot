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

            string url = "https://dl.gsu.by/logon.asp";
            var formData = new Dictionary<string, string>
            {
                { "id", userInfo.Id },
                { "password", userInfo.Password },
                { "logon", "submit" }
            };

            var content = new FormUrlEncodedContent(formData);
            var response = await _client.PostAsync(url, content);
            response.EnsureSuccessStatusCode(); // response2 needed for get dlsid (dl ssession id)

            var uri = new Uri("https://dl.gsu.by");

            string ansValue = Uri.UnescapeDataString(
                _cookieContainer?.GetCookies(uri).Cast<Cookie>().FirstOrDefault(c => c.Name == "DLSID")?.Value ?? string.Empty
            );

            _cache.Set("DLSID", ansValue, TimeSpan.FromHours(3));

            return new Cookie("DLSID", ansValue);
        }

        
    }
}

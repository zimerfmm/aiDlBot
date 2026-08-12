using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using AiDlBot.Modules.dlApi;
using AiDlBot.Modules.dlApi.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Text.Json;

namespace aiDlBot.Modules.dlService
{
    public class DlUserInitializer : IDlUserInitializer
    {
        private readonly HttpClient _client;
        private readonly IDlAuthService _authService;
        private readonly UserInfo _userInfo;
        private readonly IMemoryCache _cache;
        private readonly Uri _url = new Uri("https://dl.gsu.by/restapi/get-user-info");
        public DlUserInitializer(HttpClient client, IDlAuthService dlAuthService, UserInfo userInfo, IMemoryCache cache)
        {
            _client = client;
            _authService = dlAuthService;
            _userInfo = userInfo;
            _cache = cache;
        }

        public async Task<DLUserInfoModel> GetUserInfoAsync(UserInfo user)
        {
            string? sessionId = await _cache.GetOrCreateAsync("DLSID", async entry =>
            {
                return (await _authService.LoginAsync(_userInfo)).Value;
            });

            if (string.IsNullOrEmpty(sessionId))
            {
                throw new Exception("sessionId is null!");
            }

            var formData = new Dictionary<string, string>
            {
                { "sessionId", sessionId },
                { "removeHtmlTags", "true" }
            };

            var content = JsonContent.Create(formData);
            var response = await _client.PostAsync(_url, content);

            response.EnsureSuccessStatusCode();

            var answer = await response.Content.ReadAsStringAsync();

            DLUserInfoModel output = InitProfileFromString(answer);
            output.DLSID = sessionId;

            return output;
        }

        private DLUserInfoModel InitProfileFromString(string profile)
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            DLUserInfoModel user = JsonSerializer.Deserialize<DLUserInfoModel>(profile, options) ?? new DLUserInfoModel();

            return user;
        }
    }
}

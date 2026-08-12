using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using aiDlBot.Modules.dlService.Models;
using AiDlBot.Modules.dlApi;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace aiDlBot.Modules.dlService
{
    public class DLTaskService
    {
        private readonly HttpClient _client;
        private readonly IDLCourseService _courseService;
        private readonly IMemoryCache _cache;
        private readonly IDlAuthService _authService;
        private readonly UserInfo _userInfo;
        private readonly Uri _url = new Uri("https://dl.gsu.by/restapi/send-solution");
        public DLTaskService(HttpClient client, IDLCourseService courseService, IMemoryCache cache, IDlAuthService authService, UserInfo userInfo)
        {
            _client = client;
            _courseService = courseService;
            _cache = cache;
            _authService = authService;
            _userInfo = userInfo;
        }

        public async Task<DLTaskData> SendSolution(int taskId, string code, string fileExtension)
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
                { "nodeId", taskId.ToString() },
                { "code", code },
                { "fileExtension",  fileExtension }
            };

            var content = JsonContent.Create(formData);
            var response = await _client.PostAsync(_url, content);

            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var answer = response.Content.ReadFromJsonAsync<DLTaskData>(options).Result;
            return answer ?? new DLTaskData();
        }
    }
}

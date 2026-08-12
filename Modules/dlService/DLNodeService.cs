using aiDlBot.Modules.dlService.Config;
using aiDlBot.Modules.dlService.Interfaces;
using aiDlBot.Modules.dlService.Models;
using AiDlBot.Modules.dlApi;
using AiDlBot.Modules.dlApi.Models;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace aiDlBot.Modules.dlService
{
    public class DLNodeService : IDLNodeService
    {
        private readonly HttpClient _client;
        private readonly IDLCourseService _courseService;
        private readonly IMemoryCache _cache;
        private readonly IDlAuthService _authService;
        private readonly UserInfo _userInfo;
        private readonly Uri _url = new Uri("https://dl.gsu.by/restapi/get-node-tree");
        public DLNodeService(HttpClient client, IDLCourseService courseService, IMemoryCache cache, IDlAuthService authService, UserInfo userInfo)
        {
            _client = client;
            _courseService = courseService;
            _cache = cache;
            _authService = authService;
            _userInfo = userInfo;
        }

        public async Task<DLNodeTree> InitNodesByCourseId(string courseId)
        {
            string? sessionId = await _cache.GetOrCreateAsync("DLSID", async entry =>
            {
                return (await _authService.LoginAsync(_userInfo)).Value;
            });

            if (string.IsNullOrEmpty(sessionId))
            {
                throw new Exception("sessionId is null!");
            }

            string nodeId = await _courseService.GetRootIdByCourseId(courseId);

            var formData = new Dictionary<string, string>
            {
                { "sessionId", sessionId },
                { "courseId", courseId },
                { "nodeId", nodeId }
            };

            var content = JsonContent.Create(formData);
            var response = await _client.PostAsync(_url, content);

            response.EnsureSuccessStatusCode();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var answer = response.Content.ReadFromJsonAsync<DLNodeTree>(options).Result;
            return answer ?? new DLNodeTree();
        }
    }
}

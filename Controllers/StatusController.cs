using AiDlBot.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace AiDlBot.Controllers
{
    [ApiController]
    [Route("Status")]
    public class StatusController : ControllerBase
    {
        [HttpGet]
        public async Task<string> Get()
        {
            Status status = new();

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(status, options);

            return json;
        }
    }
}

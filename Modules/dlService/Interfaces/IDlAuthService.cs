using aiDlBot.Modules.dlService.Config;
using System.Net;

namespace aiDlBot.Modules.dlService.Interfaces
{
    public interface IDlAuthService
    {
        public Task<Cookie> LoginAsync(UserInfo userInfo);
    }
}

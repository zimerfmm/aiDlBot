using aiDlBot.Modules.dlService.Config;
using AiDlBot.Modules.dlApi.Models;

namespace aiDlBot.Modules.dlService.Interfaces
{
    public interface IDlUserInitializer
    {
        public Task<DLUserInfoModel> GetUserInfoAsync(UserInfo user);
    }
}

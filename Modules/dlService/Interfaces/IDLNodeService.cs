using aiDlBot.Modules.dlService.Models;

namespace aiDlBot.Modules.dlService.Interfaces
{
    public interface IDLNodeService
    {
        public Task<DLNodeTree> InitNodesByCourseId(string courseId);
    }
}

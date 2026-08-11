namespace aiDlBot.Modules.dlService.Interfaces
{
    public interface IDLCourseService
    {
        Task<string> GetRootIdByCourseId(string courseId);
    }
}

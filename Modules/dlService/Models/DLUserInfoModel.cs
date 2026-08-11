using System.Text.Json.Serialization;

namespace AiDlBot.Modules.dlApi.Models
{
    public class DLUserInfoModel
    {
        public int UserId { get; set; }
        public int CourseID { get; set; }
        public int NodeId { get; set; }
        public int TaskId { get; set; }
        public string CurrentStatement { get; set; } = string.Empty;
        public bool CanUseAi { get; set; }
        public string DLSID { get; set; } = string.Empty;
    }
}

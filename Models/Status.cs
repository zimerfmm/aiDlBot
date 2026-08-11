using System.Text;

namespace AiDlBot.Helpers
{
    public class Status
    {
        public SByte Code { get; set; }
        public string Info { get; set; } = string.Empty;
        public string ExtendedInfo { get; set; } = string.Empty;
        public WorkersStatus WorkersStatus { get; set; } = new WorkersStatus();
    }
}

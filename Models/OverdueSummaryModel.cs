namespace Helpdesk.Api.Models.Analytics
{
    public class OverdueSummaryModel
    {
        public long total { get; set; }
        public long open { get; set; }
        public long inProgress { get; set; }
        public long closed { get; set; }
        public long overdue { get; set; }
    }
}

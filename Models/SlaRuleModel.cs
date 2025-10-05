namespace Helpdesk.Api.Models.SlaRules
{
    public class SlaRuleModel
    {
        public ulong id { get; set; }
        public string priorityCode { get; set; } = default!;
        public int targetHours { get; set; }
        public bool isBusinessHours { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}

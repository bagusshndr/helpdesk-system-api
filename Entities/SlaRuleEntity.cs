namespace Helpdesk.Api.Entities
{
    public class SlaRuleEntity
    {
        public ulong id { get; set; }
        public string priorityCode { get; set; } = default!;
        public int targetHours { get; set; }
        public bool isBusinessHours { get; set; } = false;
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}

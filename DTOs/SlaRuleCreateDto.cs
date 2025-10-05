namespace Helpdesk.Api.Dtos.SlaRules
{
    public class SlaRuleCreateDto
    {
        public string priorityCode { get; set; } = default!;
        public int targetHours { get; set; }
        public bool isBusinessHours { get; set; } = false;
    }
}

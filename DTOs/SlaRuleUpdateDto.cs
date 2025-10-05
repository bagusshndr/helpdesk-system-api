namespace Helpdesk.Api.Dtos.SlaRules
{
    public class SlaRuleUpdateDto
    {
        public int? targetHours { get; set; }
        public bool? isBusinessHours { get; set; }
    }
}

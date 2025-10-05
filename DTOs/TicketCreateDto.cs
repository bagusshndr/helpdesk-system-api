namespace Helpdesk.Api.Dtos.Tickets
{
    public class TicketCreateDto
    {
        public ulong requesterId { get; set; }
        public string title { get; set; } = default!;
        public string description { get; set; } = default!;
        public string priorityCode { get; set; } = "MEDIUM";
        public string? category { get; set; }
        public DateTime? dueDate { get; set; }
    }
}

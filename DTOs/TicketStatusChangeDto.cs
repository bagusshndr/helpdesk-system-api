namespace Helpdesk.Api.Dtos.Tickets
{
    public class TicketStatusChangeDto
    {
        public string newStatus { get; set; } = default!;
        public ulong changedBy { get; set; }
        public string? note { get; set; }
    }
}

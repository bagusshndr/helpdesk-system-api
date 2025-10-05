namespace Helpdesk.Api.Dtos.Tickets
{
    public class TicketAssignDto
    {
        public ulong assigneeId { get; set; }
        public ulong assignedBy { get; set; }
        public string? note { get; set; }
    }
}

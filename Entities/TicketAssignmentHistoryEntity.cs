namespace Helpdesk.Api.Entities
{
    public class TicketAssignmentHistoryEntity
    {
        public ulong id { get; set; }
        public ulong ticketId { get; set; }
        public ulong assigneeId { get; set; }
        public ulong assignedBy { get; set; }
        public DateTime assignedAt { get; set; }
        public DateTime? unassignedAt { get; set; }
        public string? note { get; set; }
    }
}

namespace Helpdesk.Api.Entities
{
    public class TicketStatusHistoryEntity
    {
        public ulong id { get; set; }
        public ulong ticketId { get; set; }
        public string? oldStatus { get; set; }
        public string newStatus { get; set; } = default!;
        public ulong changedBy { get; set; }
        public string? note { get; set; }
        public DateTime changedAt { get; set; }
    }
}

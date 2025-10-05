namespace Helpdesk.Api.Entities
{
    public class TicketCommentEntity
    {
        public ulong id { get; set; }
        public ulong ticketId { get; set; }
        public ulong authorId { get; set; }
        public string body { get; set; } = default!;
        public DateTime createdAt { get; set; }
    }
}

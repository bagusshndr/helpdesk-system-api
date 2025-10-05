namespace Helpdesk.Api.Models.Tickets
{
    public class TicketModel
    {
        public ulong id { get; set; }
        public ulong requesterId { get; set; }
        public ulong? currentAssigneeId { get; set; }
        public string title { get; set; } = default!;
        public string description { get; set; } = default!;
        public string priorityCode { get; set; } = default!;
        public string statusCode { get; set; } = default!;
        public string? category { get; set; }
        public DateTime? dueDate { get; set; }
        public DateTime? closedAt { get; set; }
        public DateTime createdAt { get; set; }
        public DateTime updatedAt { get; set; }
    }
}

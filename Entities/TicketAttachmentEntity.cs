namespace Helpdesk.Api.Entities
{
    public class TicketAttachmentEntity
    {
        public ulong id { get; set; }
        public ulong ticketId { get; set; }
        public ulong uploadedBy { get; set; }
        public string fileName { get; set; } = default!;
        public string? mimeType { get; set; }
        public ulong? sizeBytes { get; set; }
        public string storagePath { get; set; } = default!;
        public DateTime uploadedAt { get; set; }
    }
}

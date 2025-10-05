namespace Helpdesk.Api.Dtos.Tickets
{
    public class AttachmentCreateDto
    {
        public ulong uploadedBy { get; set; }
        public string fileName { get; set; } = default!;
        public string? mimeType { get; set; }
        public ulong? sizeBytes { get; set; }
        public string storagePath { get; set; } = default!;
    }
}

namespace Helpdesk.Api.Dtos.Tickets
{
    public class CommentCreateDto
    {
        public ulong authorId { get; set; }
        public string body { get; set; } = default!;
    }
}

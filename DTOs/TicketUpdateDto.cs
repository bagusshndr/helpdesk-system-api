namespace Helpdesk.Api.Dtos.Tickets
{
    public class TicketUpdateDto
    {
        public string? title { get; set; }
        public string? description { get; set; }
        public string? priorityCode { get; set; }
        public string? category { get; set; }
        public DateTime? dueDate { get; set; }
    }
}

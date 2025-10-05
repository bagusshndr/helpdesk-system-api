namespace Helpdesk.Api.Dtos.Analytics
{
    public class TicketFilterDto
    {
        public DateTime? dateFrom { get; set; }  
        public DateTime? dateTo { get; set; }
        public string? status { get; set; }
        public string? priority { get; set; }
        public ulong? assigneeId { get; set; }
        public ulong? requesterId { get; set; }
        public string? search { get; set; }    
    }
}

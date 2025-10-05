using Helpdesk.Api.Dtos.Tickets;
using Helpdesk.Api.Models.Tickets;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface ITicketService
    {
        Task<(List<TicketModel> data, int total)> GetAllAsync(int page, int size, string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId);
        Task<TicketModel?> GetByIdAsync(ulong id);
        Task<TicketModel> CreateAsync(TicketCreateDto dto);
        Task<TicketModel?> UpdateAsync(ulong id, TicketUpdateDto dto);
        Task AssignAsync(ulong id, TicketAssignDto dto);
        Task ChangeStatusAsync(ulong id, TicketStatusChangeDto dto);
        Task<TicketCommentModel> AddCommentAsync(ulong ticketId, CommentCreateDto dto);
        Task<TicketAttachmentModel> AddAttachmentAsync(ulong ticketId, AttachmentCreateDto dto);
    }
}

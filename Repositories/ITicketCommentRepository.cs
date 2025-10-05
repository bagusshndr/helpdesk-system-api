using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketCommentRepository
    {
        Task<List<TicketCommentEntity>> GetByTicketAsync(ulong ticketId);
        Task<TicketCommentEntity> CreateAsync(TicketCommentEntity e);
    }
}

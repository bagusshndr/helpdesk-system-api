using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketAttachmentRepository
    {
        Task<List<TicketAttachmentEntity>> GetByTicketAsync(ulong ticketId);
        Task<TicketAttachmentEntity> CreateAsync(TicketAttachmentEntity e);
    }
}

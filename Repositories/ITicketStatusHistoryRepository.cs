using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketStatusHistoryRepository
    {
        Task<List<TicketStatusHistoryEntity>> GetByTicketAsync(ulong ticketId);
        Task<TicketStatusHistoryEntity> CreateAsync(TicketStatusHistoryEntity e);
    }
}

using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketAssignmentHistoryRepository
    {
        Task<List<TicketAssignmentHistoryEntity>> GetByTicketAsync(ulong ticketId);
        Task<TicketAssignmentHistoryEntity> CreateAsync(TicketAssignmentHistoryEntity e);
        Task CloseOpenAssignmentAsync(ulong ticketId);
    }
}

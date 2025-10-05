using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketStatusHistoryRepository : ITicketStatusHistoryRepository
    {
        private readonly AppDbContext _db;
        public TicketStatusHistoryRepository(AppDbContext db) { _db = db; }

        public Task<List<TicketStatusHistoryEntity>> GetByTicketAsync(ulong ticketId) =>
            _db.ticket_status_history.AsNoTracking()
                .Where(x => x.ticketId == ticketId)
                .OrderBy(x => x.changedAt)
                .ToListAsync();

        public async Task<TicketStatusHistoryEntity> CreateAsync(TicketStatusHistoryEntity e)
        {
            _db.ticket_status_history.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }
    }
}

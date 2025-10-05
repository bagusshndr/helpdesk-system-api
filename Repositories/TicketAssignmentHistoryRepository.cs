using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketAssignmentHistoryRepository : ITicketAssignmentHistoryRepository
    {
        private readonly AppDbContext _db;
        public TicketAssignmentHistoryRepository(AppDbContext db) { _db = db; }

        public Task<List<TicketAssignmentHistoryEntity>> GetByTicketAsync(ulong ticketId) =>
            _db.ticket_assignment_history.AsNoTracking()
                .Where(x => x.ticketId == ticketId)
                .OrderBy(x => x.assignedAt)
                .ToListAsync();

        public async Task<TicketAssignmentHistoryEntity> CreateAsync(TicketAssignmentHistoryEntity e)
        {
            _db.ticket_assignment_history.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }

        public async Task CloseOpenAssignmentAsync(ulong ticketId)
        {
            var open = await _db.ticket_assignment_history
                .Where(x => x.ticketId == ticketId && x.unassignedAt == null)
                .ToListAsync();

            if (open.Count == 0) return;
            foreach (var a in open) a.unassignedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }
    }
}

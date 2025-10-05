using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketCommentRepository : ITicketCommentRepository
    {
        private readonly AppDbContext _db;
        public TicketCommentRepository(AppDbContext db) { _db = db; }

        public Task<List<TicketCommentEntity>> GetByTicketAsync(ulong ticketId) =>
            _db.ticket_comments.AsNoTracking()
                .Where(x => x.ticketId == ticketId)
                .OrderBy(x => x.createdAt)
                .ToListAsync();

        public async Task<TicketCommentEntity> CreateAsync(TicketCommentEntity e)
        {
            _db.ticket_comments.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }
    }
}

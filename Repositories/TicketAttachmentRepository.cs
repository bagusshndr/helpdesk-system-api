using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketAttachmentRepository : ITicketAttachmentRepository
    {
        private readonly AppDbContext _db;
        public TicketAttachmentRepository(AppDbContext db) { _db = db; }

        public Task<List<TicketAttachmentEntity>> GetByTicketAsync(ulong ticketId) =>
            _db.ticket_attachments.AsNoTracking()
                .Where(x => x.ticketId == ticketId)
                .OrderByDescending(x => x.uploadedAt)
                .ToListAsync();

        public async Task<TicketAttachmentEntity> CreateAsync(TicketAttachmentEntity e)
        {
            _db.ticket_attachments.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }
    }
}

using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketRepository : ITicketRepository
    {
        private readonly AppDbContext _db;
        public TicketRepository(AppDbContext db) { _db = db; }

        public Task<TicketEntity?> GetByIdAsync(ulong id) =>
            _db.tickets.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);

        public async Task<List<TicketEntity>> GetAllAsync(int page, int size, string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId)
        {
            var q = _db.tickets.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.title.Contains(search) || x.description.Contains(search));
            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.statusCode == status);
            if (!string.IsNullOrWhiteSpace(priority))
                q = q.Where(x => x.priorityCode == priority);
            if (assigneeId.HasValue)
                q = q.Where(x => x.currentAssigneeId == assigneeId.Value);
            if (requesterId.HasValue)
                q = q.Where(x => x.requesterId == requesterId.Value);

            return await q.OrderByDescending(x => x.createdAt)
                          .Skip((page - 1) * size)
                          .Take(size)
                          .ToListAsync();
        }

        public async Task<int> CountAsync(string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId)
        {
            var q = _db.tickets.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.title.Contains(search) || x.description.Contains(search));
            if (!string.IsNullOrWhiteSpace(status))
                q = q.Where(x => x.statusCode == status);
            if (!string.IsNullOrWhiteSpace(priority))
                q = q.Where(x => x.priorityCode == priority);
            if (assigneeId.HasValue)
                q = q.Where(x => x.currentAssigneeId == assigneeId.Value);
            if (requesterId.HasValue)
                q = q.Where(x => x.requesterId == requesterId.Value);

            return await q.CountAsync();
        }

        public async Task<TicketEntity> CreateAsync(TicketEntity e)
        {
            _db.tickets.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }

        public async Task UpdateAsync(TicketEntity e)
        {
            _db.tickets.Update(e);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(ulong id)
        {
            var e = await _db.tickets.FirstOrDefaultAsync(x => x.id == id);
            if (e == null) return;
            _db.tickets.Remove(e);
            await _db.SaveChangesAsync();
        }
    }
}

using Helpdesk.Api.Data;
using Helpdesk.Api.Dtos.Analytics;
using Helpdesk.Api.Models.Analytics;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class TicketAnalyticsRepository : ITicketAnalyticsRepository
    {
        private readonly AppDbContext _db;
        public TicketAnalyticsRepository(AppDbContext db) { _db = db; }

        private IQueryable<Entities.TicketEntity> ApplyFilter(IQueryable<Entities.TicketEntity> q, TicketFilterDto f)
        {
            if (f.dateFrom.HasValue) q = q.Where(x => x.createdAt >= f.dateFrom.Value);
            if (f.dateTo.HasValue) q = q.Where(x => x.createdAt < f.dateTo.Value);
            if (!string.IsNullOrWhiteSpace(f.status)) q = q.Where(x => x.statusCode == f.status);
            if (!string.IsNullOrWhiteSpace(f.priority)) q = q.Where(x => x.priorityCode == f.priority);
            if (f.assigneeId.HasValue) q = q.Where(x => x.currentAssigneeId == f.assigneeId.Value);
            if (f.requesterId.HasValue) q = q.Where(x => x.requesterId == f.requesterId.Value);
            if (!string.IsNullOrWhiteSpace(f.search))
                q = q.Where(x => x.title.Contains(f.search!) || x.description.Contains(f.search!));
            return q;
        }

        public async Task<List<KeyCountModel>> CountByStatusAsync(TicketFilterDto f)
        {
            var q = ApplyFilter(_db.tickets.AsNoTracking(), f);
            return await q.GroupBy(x => x.statusCode)
                .Select(g => new KeyCountModel { key = g.Key, count = g.LongCount() })
                .OrderByDescending(x => x.count)
                .ToListAsync();
        }

        public async Task<List<KeyCountModel>> CountByPriorityAsync(TicketFilterDto f)
        {
            var q = ApplyFilter(_db.tickets.AsNoTracking(), f);
            return await q.GroupBy(x => x.priorityCode)
                .Select(g => new KeyCountModel { key = g.Key, count = g.LongCount() })
                .OrderByDescending(x => x.count)
                .ToListAsync();
        }

        public async Task<List<KeyCountModel>> CountByAssigneeAsync(TicketFilterDto f)
        {
            var q = ApplyFilter(_db.tickets.AsNoTracking(), f)
                .Where(x => x.currentAssigneeId != null);
            return await q.GroupBy(x => x.currentAssigneeId!.Value)
                .Select(g => new KeyCountModel { key = g.Key.ToString(), count = g.LongCount() })
                .OrderByDescending(x => x.count)
                .ToListAsync();
        }

        public async Task<OverdueSummaryModel> OverdueSummaryAsync(TicketFilterDto f)
        {
            var q = ApplyFilter(_db.tickets.AsNoTracking(), f);

            var total = await q.LongCountAsync();
            var open = await q.Where(x => x.statusCode == "OPEN").LongCountAsync();
            var inProg = await q.Where(x => x.statusCode == "IN_PROGRESS").LongCountAsync();
            var closed = await q.Where(x => x.statusCode == "CLOSED").LongCountAsync();

            var now = DateTime.UtcNow;
            var overdue = await q.Where(x => x.dueDate != null && x.dueDate < now && x.statusCode != "CLOSED")
                                 .LongCountAsync();

            return new OverdueSummaryModel
            {
                total = total,
                open = open,
                inProgress = inProg,
                closed = closed,
                overdue = overdue
            };
        }
    }
}

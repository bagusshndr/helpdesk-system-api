using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class SlaRuleRepository : ISlaRuleRepository
    {
        private readonly AppDbContext _db;
        public SlaRuleRepository(AppDbContext db) { _db = db; }

        public Task<SlaRuleEntity?> GetByPriorityAsync(string priorityCode) =>
            _db.sla_rules.AsNoTracking().FirstOrDefaultAsync(x => x.priorityCode == priorityCode);

        public Task<List<SlaRuleEntity>> GetAllAsync() =>
            _db.sla_rules.AsNoTracking().OrderBy(x => x.priorityCode).ToListAsync();

        public async Task<SlaRuleEntity> CreateAsync(SlaRuleEntity e)
        {
            _db.sla_rules.Add(e);
            await _db.SaveChangesAsync();
            return e;
        }

        public async Task UpdateAsync(SlaRuleEntity e)
        {
            _db.sla_rules.Update(e);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(ulong id)
        {
            var e = await _db.sla_rules.FirstOrDefaultAsync(x => x.id == id);
            if (e == null) return;
            _db.sla_rules.Remove(e);
            await _db.SaveChangesAsync();
        }

        public Task<SlaRuleEntity?> GetByIdAsync(ulong id) =>
            _db.sla_rules.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);
    }
}

using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class RoleRepository : IRoleRepository
    {
        private readonly AppDbContext _db;
        public RoleRepository(AppDbContext db) { _db = db; }

        public Task<RoleEntity?> GetByIdAsync(ulong id) =>
            _db.roles.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);

        public Task<RoleEntity?> GetByCodeAsync(string code) =>
            _db.roles.AsNoTracking().FirstOrDefaultAsync(x => x.code == code);

        public async Task<List<RoleEntity>> GetAllAsync(int page = 1, int size = 50, string? search = null)
        {
            var q = _db.roles.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.code.Contains(search) || x.name.Contains(search));
            return await q.OrderBy(x => x.code)
                          .Skip((page - 1) * size)
                          .Take(size)
                          .ToListAsync();
        }

        public async Task<int> CountAsync(string? search = null)
        {
            var q = _db.roles.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.code.Contains(search) || x.name.Contains(search));
            return await q.CountAsync();
        }

        public async Task<RoleEntity> CreateAsync(RoleEntity entity)
        {
            _db.roles.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(RoleEntity entity)
        {
            _db.roles.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(ulong id)
        {
            var e = await _db.roles.FirstOrDefaultAsync(x => x.id == id);
            if (e == null) return;
            _db.roles.Remove(e);
            await _db.SaveChangesAsync();
        }
    }
}

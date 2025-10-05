using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;
        public UserRepository(AppDbContext db) { _db = db; }

        public Task<UserEntity?> GetByIdAsync(ulong id) =>
            _db.users.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);

        public Task<UserEntity?> GetByEmailAsync(string email) =>
            _db.users.AsNoTracking().FirstOrDefaultAsync(x => x.email == email);

        public async Task<List<UserEntity>> GetAllAsync(int page = 1, int size = 20, string? search = null, bool? isActive = null)
        {
            var q = _db.users.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.email.Contains(search) || x.fullName.Contains(search));
            if (isActive.HasValue)
                q = q.Where(x => x.isActive == isActive.Value);
            return await q.OrderByDescending(x => x.createdAt)
                          .Skip((page - 1) * size)
                          .Take(size)
                          .ToListAsync();
        }

        public async Task<int> CountAsync(string? search = null, bool? isActive = null)
        {
            var q = _db.users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
                q = q.Where(x => x.email.Contains(search) || x.fullName.Contains(search));
            if (isActive.HasValue)
                q = q.Where(x => x.isActive == isActive.Value);
            return await q.CountAsync();
        }

        public async Task<UserEntity> CreateAsync(UserEntity entity)
        {
            _db.users.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task UpdateAsync(UserEntity entity)
        {
            _db.users.Update(entity);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(ulong id)
        {
            var e = await _db.users.FirstOrDefaultAsync(x => x.id == id);
            if (e == null) return;
            _db.users.Remove(e);
            await _db.SaveChangesAsync();
        }
    }
}

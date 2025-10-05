using Helpdesk.Api.Data;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Helpdesk.Api.Repositories.Implementations
{
    public class UserRoleRepository : IUserRoleRepository
    {
        private readonly AppDbContext _db;
        public UserRoleRepository(AppDbContext db) { _db = db; }

        public Task<UserRoleEntity?> GetByIdAsync(ulong id) =>
            _db.user_roles.AsNoTracking().FirstOrDefaultAsync(x => x.id == id);

        public Task<UserRoleEntity?> GetByUserAndRoleAsync(ulong userId, ulong roleId) =>
            _db.user_roles.AsNoTracking().FirstOrDefaultAsync(x => x.userId == userId && x.roleId == roleId);

        public Task<List<UserRoleEntity>> GetByUserAsync(ulong userId) =>
            _db.user_roles.AsNoTracking().Where(x => x.userId == userId).ToListAsync();

        public async Task<UserRoleEntity> CreateAsync(UserRoleEntity entity)
        {
            _db.user_roles.Add(entity);
            await _db.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(ulong id)
        {
            var e = await _db.user_roles.FirstOrDefaultAsync(x => x.id == id);
            if (e == null) return;
            _db.user_roles.Remove(e);
            await _db.SaveChangesAsync();
        }
    }
}

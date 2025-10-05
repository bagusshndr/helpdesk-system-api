using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface IRoleRepository
    {
        Task<RoleEntity?> GetByIdAsync(ulong id);
        Task<RoleEntity?> GetByCodeAsync(string code);
        Task<List<RoleEntity>> GetAllAsync(int page = 1, int size = 50, string? search = null);
        Task<int> CountAsync(string? search = null);
        Task<RoleEntity> CreateAsync(RoleEntity entity);
        Task UpdateAsync(RoleEntity entity);
        Task DeleteAsync(ulong id);
    }
}

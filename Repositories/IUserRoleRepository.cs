using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface IUserRoleRepository
    {
        Task<UserRoleEntity?> GetByIdAsync(ulong id);
        Task<UserRoleEntity?> GetByUserAndRoleAsync(ulong userId, ulong roleId);
        Task<List<UserRoleEntity>> GetByUserAsync(ulong userId);
        Task<UserRoleEntity> CreateAsync(UserRoleEntity entity);
        Task DeleteAsync(ulong id);
    }
}

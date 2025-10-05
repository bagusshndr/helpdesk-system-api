using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<UserEntity?> GetByIdAsync(ulong id);
        Task<UserEntity?> GetByEmailAsync(string email);
        Task<List<UserEntity>> GetAllAsync(int page = 1, int size = 20, string? search = null, bool? isActive = null);
        Task<int> CountAsync(string? search = null, bool? isActive = null);
        Task<UserEntity> CreateAsync(UserEntity entity);
        Task UpdateAsync(UserEntity entity);
        Task DeleteAsync(ulong id);
    }
}

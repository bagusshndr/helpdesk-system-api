using Helpdesk.Api.DTOs;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Models.UserRoles;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;

namespace Helpdesk.Api.Services.Implementations
{
    public class UserRoleService : IUserRoleService
    {
        private readonly IUserRoleRepository _repo;
        public UserRoleService(IUserRoleRepository repo) { _repo = repo; }

        public async Task<List<UserRoleModel>> GetByUserAsync(ulong userId)
        {
            var list = await _repo.GetByUserAsync(userId);
            return list.Select(Map).ToList();
        }

        public async Task<UserRoleModel> CreateAsync(UserRoleCreateDto dto)
        {
            var entity = new UserRoleEntity { userId = dto.userId, roleId = dto.roleId };
            var created = await _repo.CreateAsync(entity);
            return Map(created);
        }

        public Task DeleteAsync(ulong id) => _repo.DeleteAsync(id);

        private static UserRoleModel Map(UserRoleEntity e) => new()
        {
            id = e.id,
            userId = e.userId,
            roleId = e.roleId,
            createdAt = e.createdAt
        };
    }
}

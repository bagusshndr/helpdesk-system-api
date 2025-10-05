using Helpdesk.Api.DTOs;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Models.Roles;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;

namespace Helpdesk.Api.Services.Implementations
{
    public class RoleService : IRoleService
    {
        private readonly IRoleRepository _repo;
        public RoleService(IRoleRepository repo) { _repo = repo; }

        public async Task<(List<RoleModel> data, int total)> GetAllAsync(int page, int size, string? search)
        {
            var list = await _repo.GetAllAsync(page, size, search);
            var total = await _repo.CountAsync(search);
            return (list.Select(Map).ToList(), total);
        }

        public async Task<RoleModel?> GetByIdAsync(ulong id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<RoleModel> CreateAsync(RoleCreateDto dto)
        {
            var entity = new RoleEntity { code = dto.code.Trim(), name = dto.name.Trim() };
            var created = await _repo.CreateAsync(entity);
            return Map(created);
        }

        public async Task<RoleModel?> UpdateAsync(ulong id, RoleUpdateDto dto)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;
            if (!string.IsNullOrWhiteSpace(dto.name)) e.name = dto.name.Trim();
            await _repo.UpdateAsync(e);
            return Map(e);
        }

        public Task DeleteAsync(ulong id) => _repo.DeleteAsync(id);

        private static RoleModel Map(RoleEntity e) => new()
        {
            id = e.id,
            code = e.code,
            name = e.name,
            createdAt = e.createdAt
        };
    }
}

using Helpdesk.Api.DTOs;
using Helpdesk.Api.Models.Roles;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface IRoleService
    {
        Task<(List<RoleModel> data, int total)> GetAllAsync(int page, int size, string? search);
        Task<RoleModel?> GetByIdAsync(ulong id);
        Task<RoleModel> CreateAsync(RoleCreateDto dto);
        Task<RoleModel?> UpdateAsync(ulong id, RoleUpdateDto dto);
        Task DeleteAsync(ulong id);
    }
}

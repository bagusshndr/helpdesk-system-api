using Helpdesk.Api.DTOs;
using Helpdesk.Api.Models.UserRoles;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface IUserRoleService
    {
        Task<List<UserRoleModel>> GetByUserAsync(ulong userId);
        Task<UserRoleModel> CreateAsync(UserRoleCreateDto dto);
        Task DeleteAsync(ulong id);
    }
}

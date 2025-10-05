using Helpdesk.Api.DTOs;
using Helpdesk.Api.Models.Users;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<(List<UserModel> data, int total)> GetAllAsync(int page, int size, string? search, bool? isActive);
        Task<UserModel?> GetByIdAsync(ulong id);
        Task<UserModel> CreateAsync(UserCreateDto dto);
        Task<UserModel?> UpdateAsync(ulong id, UserUpdateDto dto);
        Task DeleteAsync(ulong id);
    }
}

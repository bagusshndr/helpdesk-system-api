using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketRepository
    {
        Task<TicketEntity?> GetByIdAsync(ulong id);
        Task<List<TicketEntity>> GetAllAsync(int page, int size, string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId);
        Task<int> CountAsync(string? search, string? status, string? priority, ulong? assigneeId, ulong? requesterId);
        Task<TicketEntity> CreateAsync(TicketEntity e);
        Task UpdateAsync(TicketEntity e);
        Task DeleteAsync(ulong id);
    }
}

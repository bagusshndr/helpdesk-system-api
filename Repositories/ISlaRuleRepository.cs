using Helpdesk.Api.Entities;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ISlaRuleRepository
    {
        Task<SlaRuleEntity?> GetByPriorityAsync(string priorityCode);
        Task<List<SlaRuleEntity>> GetAllAsync();
        Task<SlaRuleEntity> CreateAsync(SlaRuleEntity e);
        Task UpdateAsync(SlaRuleEntity e);
        Task DeleteAsync(ulong id);
        Task<SlaRuleEntity?> GetByIdAsync(ulong id);
    }
}

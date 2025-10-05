using Helpdesk.Api.Dtos.SlaRules;
using Helpdesk.Api.Models.SlaRules;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface ISlaRuleService
    {
        Task<List<SlaRuleModel>> GetAllAsync();
        Task<SlaRuleModel?> GetByIdAsync(ulong id);
        Task<SlaRuleModel> CreateAsync(SlaRuleCreateDto dto);
        Task<SlaRuleModel?> UpdateAsync(ulong id, SlaRuleUpdateDto dto);
        Task DeleteAsync(ulong id);
    }
}

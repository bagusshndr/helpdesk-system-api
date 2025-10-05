using Helpdesk.Api.Dtos.SlaRules;
using Helpdesk.Api.Entities;
using Helpdesk.Api.Models.SlaRules;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;

namespace Helpdesk.Api.Services.Implementations
{
    public class SlaRuleService : ISlaRuleService
    {
        private readonly ISlaRuleRepository _repo;
        public SlaRuleService(ISlaRuleRepository repo) { _repo = repo; }

        public async Task<List<SlaRuleModel>> GetAllAsync()
        {
            var list = await _repo.GetAllAsync();
            return list.Select(Map).ToList();
        }

        public async Task<SlaRuleModel?> GetByIdAsync(ulong id)
        {
            var e = await _repo.GetByIdAsync(id);
            return e == null ? null : Map(e);
        }

        public async Task<SlaRuleModel> CreateAsync(SlaRuleCreateDto dto)
        {
            var e = new SlaRuleEntity
            {
                priorityCode = dto.priorityCode.Trim(),
                targetHours = dto.targetHours,
                isBusinessHours = dto.isBusinessHours
            };
            var created = await _repo.CreateAsync(e);
            return Map(created);
        }

        public async Task<SlaRuleModel?> UpdateAsync(ulong id, SlaRuleUpdateDto dto)
        {
            var e = await _repo.GetByIdAsync(id);
            if (e == null) return null;
            if (dto.targetHours.HasValue) e.targetHours = dto.targetHours.Value;
            if (dto.isBusinessHours.HasValue) e.isBusinessHours = dto.isBusinessHours.Value;
            await _repo.UpdateAsync(e);
            return Map(e);
        }

        public Task DeleteAsync(ulong id) => _repo.DeleteAsync(id);

        private static SlaRuleModel Map(SlaRuleEntity e) => new()
        {
            id = e.id,
            priorityCode = e.priorityCode,
            targetHours = e.targetHours,
            isBusinessHours = e.isBusinessHours,
            createdAt = e.createdAt,
            updatedAt = e.updatedAt
        };
    }
}

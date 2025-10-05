using Helpdesk.Api.Dtos.Analytics;
using Helpdesk.Api.Models.Analytics;
using Helpdesk.Api.Repositories.Interfaces;
using Helpdesk.Api.Services.Interfaces;

namespace Helpdesk.Api.Services.Implementations
{
    public class TicketAnalyticsService : ITicketAnalyticsService
    {
        private readonly ITicketAnalyticsRepository _repo;
        public TicketAnalyticsService(ITicketAnalyticsRepository repo) { _repo = repo; }

        public Task<List<KeyCountModel>> ByStatusAsync(TicketFilterDto f) => _repo.CountByStatusAsync(f);
        public Task<List<KeyCountModel>> ByPriorityAsync(TicketFilterDto f) => _repo.CountByPriorityAsync(f);
        public Task<List<KeyCountModel>> ByAssigneeAsync(TicketFilterDto f) => _repo.CountByAssigneeAsync(f);
        public Task<OverdueSummaryModel> OverdueAsync(TicketFilterDto f) => _repo.OverdueSummaryAsync(f);
    }
}

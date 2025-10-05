using Helpdesk.Api.Dtos.Analytics;
using Helpdesk.Api.Models.Analytics;

namespace Helpdesk.Api.Repositories.Interfaces
{
    public interface ITicketAnalyticsRepository
    {
        Task<List<KeyCountModel>> CountByStatusAsync(TicketFilterDto f);
        Task<List<KeyCountModel>> CountByPriorityAsync(TicketFilterDto f);
        Task<List<KeyCountModel>> CountByAssigneeAsync(TicketFilterDto f);
        Task<OverdueSummaryModel> OverdueSummaryAsync(TicketFilterDto f);
    }
}

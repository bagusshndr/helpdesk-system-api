using Helpdesk.Api.Dtos.Analytics;
using Helpdesk.Api.Models.Analytics;

namespace Helpdesk.Api.Services.Interfaces
{
    public interface ITicketAnalyticsService
    {
        Task<List<KeyCountModel>> ByStatusAsync(TicketFilterDto f);
        Task<List<KeyCountModel>> ByPriorityAsync(TicketFilterDto f);
        Task<List<KeyCountModel>> ByAssigneeAsync(TicketFilterDto f);
        Task<OverdueSummaryModel> OverdueAsync(TicketFilterDto f);
    }
}

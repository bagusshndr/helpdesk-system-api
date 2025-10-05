using Helpdesk.Api.Dtos.Analytics;
using Helpdesk.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers
{
    [ApiController]
    [Route("api/analytics")]
    public class AnalyticsController : ControllerBase
    {
        private readonly ITicketAnalyticsService _svc;
        public AnalyticsController(ITicketAnalyticsService svc) { _svc = svc; }

        [HttpGet("status")]
        public async Task<IActionResult> ByStatus([FromQuery] TicketFilterDto f)
            => Ok(await _svc.ByStatusAsync(f));

        [HttpGet("priority")]
        public async Task<IActionResult> ByPriority([FromQuery] TicketFilterDto f)
            => Ok(await _svc.ByPriorityAsync(f));

        [HttpGet("assignee")]
        public async Task<IActionResult> ByAssignee([FromQuery] TicketFilterDto f)
            => Ok(await _svc.ByAssigneeAsync(f));

        [HttpGet("overdue")]
        public async Task<IActionResult> Overdue([FromQuery] TicketFilterDto f)
            => Ok(await _svc.OverdueAsync(f));
    }
}

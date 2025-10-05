using Helpdesk.Api.Dtos.Tickets;
using Helpdesk.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _svc;
        public TicketsController(ITicketService svc) { _svc = svc; }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int size = 20,
            [FromQuery] string? search = null, [FromQuery] string? status = null,
            [FromQuery] string? priority = null, [FromQuery] ulong? assigneeId = null, [FromQuery] ulong? requesterId = null)
        {
            var (data, total) = await _svc.GetAllAsync(page, size, search, status, priority, assigneeId, requesterId);
            return Ok(new { data, total, page, size });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] ulong id)
        {
            var item = await _svc.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TicketCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] ulong id, [FromBody] TicketUpdateDto dto)
        {
            var updated = await _svc.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpPost("{id}/assign")]
        public async Task<IActionResult> Assign([FromRoute] ulong id, [FromBody] TicketAssignDto dto)
        {
            await _svc.AssignAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id}/status")]
        public async Task<IActionResult> ChangeStatus([FromRoute] ulong id, [FromBody] TicketStatusChangeDto dto)
        {
            await _svc.ChangeStatusAsync(id, dto);
            return NoContent();
        }

        [HttpPost("{id}/comments")]
        public async Task<IActionResult> AddComment([FromRoute] ulong id, [FromBody] CommentCreateDto dto)
        {
            var c = await _svc.AddCommentAsync(id, dto);
            return Ok(c);
        }

        [HttpPost("{id}/attachments")]
        public async Task<IActionResult> AddAttachment([FromRoute] ulong id, [FromBody] AttachmentCreateDto dto)
        {
            var a = await _svc.AddAttachmentAsync(id, dto);
            return Ok(a);
        }
    }
}

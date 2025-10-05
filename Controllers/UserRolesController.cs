using Helpdesk.Api.DTOs;
using Helpdesk.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Helpdesk.Api.Controllers
{
    [ApiController]
    [Route("api/user-roles")]
    public class UserRolesController : ControllerBase
    {
        private readonly IUserRoleService _svc;
        public UserRolesController(IUserRoleService svc) { _svc = svc; }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetByUser([FromRoute] ulong userId)
        {
            var list = await _svc.GetByUserAsync(userId);
            return Ok(list);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRoleCreateDto dto)
        {
            var created = await _svc.CreateAsync(dto);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] ulong id)
        {
            await _svc.DeleteAsync(id);
            return NoContent();
        }
    }
}

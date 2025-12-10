using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.information_general;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TeamController : ControllerBase
    {
        private readonly ITeamService _teamService;
        
        public TeamController(ITeamService teamService)
        {
            _teamService = teamService;
        }
        
        // GET: api/team
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TeamMemberResponseDTO>>> GetAll()
        {
            var members = await _teamService.GetAllAsync();
            return Ok(members);
        }
        
        // POST: api/team
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TeamMemberResponseDTO>> Create([FromForm] TeamMemberCreateDTO dto, IFormFile? imageFile)
        {
            var created = await _teamService.CreateAsync(dto, imageFile);
            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }
        
        // PUT: api/team/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TeamMemberResponseDTO>> Update(int id, [FromForm] TeamMemberUpdateDTO dto, IFormFile? imageFile)
        {
            var updated = await _teamService.UpdateAsync(id, dto, imageFile);
            if (updated == null)
            {
                return NotFound();
            }
            
            return Ok(updated);
        }
        
        // DELETE: api/team/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _teamService.DeleteAsync(id);
            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}

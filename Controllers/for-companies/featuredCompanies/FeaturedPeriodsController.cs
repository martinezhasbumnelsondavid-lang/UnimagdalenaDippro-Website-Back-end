using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.ForCompanies.FeaturedCompanies
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeaturedPeriodsController : ControllerBase
    {
        private readonly IFeaturedPeriodService _service;

        public FeaturedPeriodsController(IFeaturedPeriodService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FeaturedPeriodResponseDTO>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<FeaturedPeriodResponseDTO>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpGet("current")]
        public async Task<ActionResult<FeaturedPeriodResponseDTO>> GetCurrent()
        {
            var result = await _service.GetCurrentAsync();
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<FeaturedPeriodResponseDTO>> Create([FromBody] FeaturedPeriodCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<FeaturedPeriodResponseDTO>> Update(int id, [FromBody] FeaturedPeriodUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto);
            if (updated == null) return NotFound();
            return Ok(updated);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                return deleted ? NoContent() : NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}



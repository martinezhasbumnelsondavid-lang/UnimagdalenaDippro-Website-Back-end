using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.ForCompanies.FeaturedCompanies
{
    [ApiController]
    [Route("api/[controller]")]
    public class AllyCompaniesController : ControllerBase
    {
        private readonly IAllyCompanyService _service;

        public AllyCompaniesController(IAllyCompanyService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AllyCompanyResponseDTO>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<AllyCompanyResponseDTO>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<AllyCompanyResponseDTO>> Create([FromForm] AllyCompanyCreateDTO dto, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto, logoFile);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<AllyCompanyResponseDTO>> Update(int id, [FromForm] AllyCompanyUpdateDTO dto, IFormFile? logoFile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto, logoFile);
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



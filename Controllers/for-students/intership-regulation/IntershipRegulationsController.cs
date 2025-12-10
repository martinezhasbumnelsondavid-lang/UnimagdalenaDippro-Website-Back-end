using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.ForStudents.IntershipRegulations;
using dippro_website_backEnd.Services.Interfaces.ForStudents.IntershipRegulation;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IntershipRegulationsController : ControllerBase
    {
        private readonly IIntershipRegulationService _service;

        public IntershipRegulationsController(IIntershipRegulationService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<IntershipRegulationResponseDTO>>> GetAll([FromQuery] int? columnNumber)
        {
            var regulations = await _service.GetAllAsync(columnNumber);
            return Ok(regulations);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<IntershipRegulationResponseDTO>> GetById(int id)
        {
            var regulation = await _service.GetByIdAsync(id);
            if (regulation == null)
                return NotFound(new { message = "Reglamento no encontrado." });

            return Ok(regulation);
        }
        
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<IntershipRegulationResponseDTO>> Create(
            [FromForm] string title,
            [FromForm] string iconName,
            [FromForm] int columnNumber,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new IntershipRegulationCreateDTO
            {
                Title = title,
                IconName = string.IsNullOrWhiteSpace(iconName) ? "FileText" : iconName,
                ColumnNumber = columnNumber
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.CreateAsync(dto, file);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al crear el reglamento: {ex.Message}" });
            }
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<IntershipRegulationResponseDTO>> Update(
            int id,
            [FromForm] string title,
            [FromForm] string iconName,
            [FromForm] int columnNumber,
            [FromForm] IFormFile? file)
        {
            var dto = new IntershipRegulationUpdateDTO
            {
                Title = title,
                IconName = string.IsNullOrWhiteSpace(iconName) ? "FileText" : iconName,
                ColumnNumber = columnNumber
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(id, dto, file);
                if (updated == null)
                    return NotFound(new { message = "Reglamento no encontrado." });

                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al actualizar el reglamento: {ex.Message}" });
            }
        }
        
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Reglamento no encontrado." });

            return NoContent();
        }
    }
}
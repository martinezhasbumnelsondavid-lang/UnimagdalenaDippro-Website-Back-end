using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.PrePracticas;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.PrePracticas
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrePracticasDocumentResourcesController : ControllerBase
    {
        private readonly IPrePracticasDocumentResourceService _service;

        public PrePracticasDocumentResourcesController(IPrePracticasDocumentResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrePracticasDocumentResourceResponseDTO>>> GetAll(
            [FromQuery] PrePracticasDocumentResourceType? resourceType = null)
        {
            var documents = await _service.GetAllAsync(resourceType);
            return Ok(documents);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PrePracticasDocumentResourceResponseDTO>> GetById(int id)
        {
            var document = await _service.GetByIdAsync(id);
            if (document == null)
                return NotFound();

            return Ok(document);
        }
        
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<PrePracticasDocumentResourceResponseDTO>> Create(
            [FromForm] string title,
            [FromForm] PrePracticasDocumentResourceType resourceType,
            [FromForm] string? description,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new PrePracticasDocumentResourceCreateDTO
            {
                Title = title,
                ResourceType = resourceType,
                Description = description
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto, file);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<PrePracticasDocumentResourceResponseDTO>> Update(
            int id,
            [FromForm] string title,
            [FromForm] PrePracticasDocumentResourceType resourceType,
            [FromForm] string? description,
            [FromForm] IFormFile? file)
        {
            var dto = new PrePracticasDocumentResourceUpdateDTO
            {
                Title = title,
                ResourceType = resourceType,
                Description = description
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto, file);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}


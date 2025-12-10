using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Gedoprac;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.Gedoprac
{
    [ApiController]
    [Route("api/[controller]")]
    public class GedopracDocumentResourcesController : ControllerBase
    {
        private readonly IGedopracDocumentResourceService _service;

        public GedopracDocumentResourcesController(IGedopracDocumentResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GedopracDocumentResourceResponseDTO>>> GetAll(
            [FromQuery] GedopracCardType? cardType = null,
            [FromQuery] GedopracDocumentCategory? category = null)
        {
            var documents = await _service.GetAllAsync(cardType, category);
            return Ok(documents);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GedopracDocumentResourceResponseDTO>> GetById(int id)
        {
            var document = await _service.GetByIdAsync(id);
            if (document == null)
                return NotFound();

            return Ok(document);
        }
        
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<GedopracDocumentResourceResponseDTO>> Create(
            [FromForm] string title,
            [FromForm] GedopracCardType cardType,
            [FromForm] string? description,
            [FromForm] GedopracDocumentCategory category,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new GedopracDocumentResourceCreateDTO
            {
                Title = title,
                CardType = cardType,
                Description = description,
                Category = category
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto, file);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<GedopracDocumentResourceResponseDTO>> Update(
            int id,
            [FromForm] string title,
            [FromForm] string? description,
            [FromForm] GedopracDocumentCategory category,
            [FromForm] IFormFile? file)
        {
            var dto = new GedopracDocumentResourceUpdateDTO
            {
                Title = title,
                Description = description,
                Category = category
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


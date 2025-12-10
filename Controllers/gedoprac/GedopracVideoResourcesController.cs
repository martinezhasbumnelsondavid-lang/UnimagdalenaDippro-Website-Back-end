using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Gedoprac;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.Gedoprac
{
    [ApiController]
    [Route("api/[controller]")]
    public class GedopracVideoResourcesController : ControllerBase
    {
        private readonly IGedopracVideoResourceService _service;

        public GedopracVideoResourcesController(IGedopracVideoResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<GedopracVideoResourceResponseDTO>>> GetAll(
            [FromQuery] GedopracCardType? cardType = null)
        {
            var videos = await _service.GetAllAsync(cardType);
            return Ok(videos);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GedopracVideoResourceResponseDTO>> GetById(int id)
        {
            var video = await _service.GetByIdAsync(id);
            if (video == null)
                return NotFound();

            return Ok(video);
        }
        
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<GedopracVideoResourceResponseDTO>> Create(
            [FromForm] string title,
            [FromForm] string fileUrl,
            [FromForm] string? description,
            [FromForm] string? duration,
            [FromForm] string? thumbnailUrl,
            [FromForm] GedopracCardType cardType)
        {
            var dto = new GedopracVideoResourceCreateDTO
            {
                Title = title,
                FileUrl = fileUrl,
                Description = description,
                Duration = duration,
                ThumbnailUrl = thumbnailUrl,
                CardType = cardType
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<GedopracVideoResourceResponseDTO>> Update(
            int id,
            [FromForm] string title,
            [FromForm] string fileUrl,
            [FromForm] string? description,
            [FromForm] string? duration,
            [FromForm] string? thumbnailUrl)
        {
            var dto = new GedopracVideoResourceUpdateDTO
            {
                Title = title,
                FileUrl = fileUrl,
                Description = description,
                Duration = duration,
                ThumbnailUrl = thumbnailUrl
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateAsync(id, dto);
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


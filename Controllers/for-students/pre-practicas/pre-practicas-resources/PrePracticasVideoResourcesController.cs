using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Services.Interfaces.PrePracticas;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.PrePracticas
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrePracticasVideoResourcesController : ControllerBase
    {
        private readonly IPrePracticasVideoResourceService _service;

        public PrePracticasVideoResourcesController(IPrePracticasVideoResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PrePracticasVideoResourceResponseDTO>>> GetAll()
        {
            var videos = await _service.GetAllAsync();
            return Ok(videos);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PrePracticasVideoResourceResponseDTO>> GetById(int id)
        {
            var video = await _service.GetByIdAsync(id);
            if (video == null)
                return NotFound();

            return Ok(video);
        }
        
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<PrePracticasVideoResourceResponseDTO>> Create(
            [FromForm] string title,
            [FromForm] string videoUrl,
            [FromForm] string? description,
            [FromForm] string? thumbnailUrl,
            [FromForm] string? duration)
        {
            var dto = new PrePracticasVideoResourceCreateDTO
            {
                Title = title,
                VideoUrl = videoUrl,
                Description = description,
                ThumbnailUrl = thumbnailUrl,
                Duration = duration
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<PrePracticasVideoResourceResponseDTO>> Update(
            int id,
            [FromForm] string title,
            [FromForm] string videoUrl,
            [FromForm] string? description,
            [FromForm] string? thumbnailUrl,
            [FromForm] string? duration)
        {
            var dto = new PrePracticasVideoResourceUpdateDTO
            {
                Title = title,
                VideoUrl = videoUrl,
                Description = description,
                ThumbnailUrl = thumbnailUrl,
                Duration = duration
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


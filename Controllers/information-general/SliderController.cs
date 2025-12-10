using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.HeroImages;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SliderController : ControllerBase
    {
        private readonly IHeroImageService _service;

        public SliderController(IHeroImageService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<HeroImageResponseDTO>>> GetAll()
        {
            var slides = await _service.GetAllAsync(HeroImageType.Slider);
            return Ok(slides);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<HeroImageResponseDTO>> GetById(int id)
        {
            var slide = await _service.GetByIdAsync(id);
            if (slide == null) return NotFound();
            return Ok(slide);
        }
        
        [HttpPost("upload")]
        public async Task<IActionResult> UploadImage([FromForm] IFormFile file, [FromForm] string? title)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No se ha enviado ningún archivo." });

            var dto = new HeroImageCreateDTO
            {
                Type = HeroImageType.Slider,
                Title = title
            };

            try
            {
                var created = await _service.CreateAsync(dto, file);
                return Ok(created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSlide(int id, [FromForm] string? title, [FromForm] IFormFile? file)
        {
            var dto = new HeroImageUpdateDTO
            {
                Title = title
            };

            var updated = await _service.UpdateAsync(id, dto, file);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpPut("update-file/{id}")]
        public async Task<IActionResult> UpdateSlideFile(int id, [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "No se ha enviado ningún archivo para actualizar." });

            var updated = await _service.UpdateAsync(id, new HeroImageUpdateDTO(), file);
            if (updated == null) return NotFound();

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound();
            
            return NoContent();
        }
    }
}

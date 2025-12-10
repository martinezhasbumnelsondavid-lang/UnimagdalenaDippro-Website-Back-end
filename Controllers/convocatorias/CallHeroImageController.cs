using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.HeroImages;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CallHeroImageController : ControllerBase
    {
        private readonly IHeroImageService _service;
        
        public CallHeroImageController(IHeroImageService service)
        {
            _service = service;
        }
        
        // GET: api/CallHeroImage
        [HttpGet]
        public async Task<ActionResult<HeroImageResponseDTO>> GetImage()
        {
            var image = await _service.GetByTypeAsync(HeroImageType.Convocatorias);

            if (image == null)
            {
                return Ok(new HeroImageResponseDTO
                {
                    Id = 1,
                    Type = HeroImageType.Convocatorias,
                    ImageUrl = string.Empty,
                    Title = null,
                    Order = null
                });
            }

            return Ok(image);
        }
        
        // POST: api/CallHeroImage/update/1
        [HttpPost("update/{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UploadImage(int id, [FromForm] IFormFile file)
        {
            if (id != 1)
            {
                return BadRequest("Solo se puede actualizar el registro de imagen de fondo con Id=1.");
            }
            
            if (file == null || file.Length == 0)
            {
                return BadRequest("No se ha proporcionado ningún archivo.");
            }
            
            var existing = await _service.GetByTypeAsync(HeroImageType.Convocatorias);
            
            if (existing == null)
            {
                var createDto = new HeroImageCreateDTO
                {
                    Type = HeroImageType.Convocatorias
                };
                var created = await _service.CreateAsync(createDto, file);
                return Ok(new { ImageUrl = created.ImageUrl });
            }
            else
            {
                var updateDto = new HeroImageUpdateDTO();
                var updated = await _service.UpdateAsync(existing.Id, updateDto, file);
                return Ok(new { ImageUrl = updated!.ImageUrl });
            }
        }
        
        // DELETE: api/CallHeroImage/delete/1
        [HttpDelete("delete/{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteImage(int id)
        {
            if (id != 1)
            {
                return BadRequest("Solo se puede eliminar el registro de imagen de fondo con Id=1.");
            }
            
            var existing = await _service.GetByTypeAsync(HeroImageType.Convocatorias);
            
            if (existing == null || string.IsNullOrEmpty(existing.ImageUrl))
            {
                return NotFound("No hay imagen de fondo configurada para eliminar.");
            }
            
            // En lugar de eliminar, limpiamos la URL
            var cleared = await _service.ClearImageUrlAsync(existing.Id);
            if (cleared == null)
                return NotFound("No se encontró la imagen.");
            
            return NoContent();
        }
    }
}

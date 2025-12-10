using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.HeroImages;

namespace dippro_website_backEnd.Controllers.Shared.HeroImages
{
    [Route("api/[controller]")]
    [ApiController]
    public class HeroImagesController : ControllerBase
    {
        private readonly IHeroImageService _service;

        public HeroImagesController(IHeroImageService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<HeroImageResponseDTO>>> GetAll([FromQuery] HeroImageType? type = null)
        {
            var images = await _service.GetAllAsync(type);
            return Ok(images);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<HeroImageResponseDTO>> GetById(int id)
        {
            var image = await _service.GetByIdAsync(id);
            if (image == null)
                return NotFound(new { message = "Imagen no encontrada." });

            return Ok(image);
        }
        
        [HttpGet("by-type/{type}")]
        public async Task<ActionResult<HeroImageResponseDTO>> GetByType(HeroImageType type)
        {
            var image = await _service.GetByTypeAsync(type);
            if (image == null)
                return NotFound(new { message = $"No se encontró imagen hero para el tipo {type}." });

            return Ok(image);
        }
        
        [HttpPost]
        public async Task<ActionResult<HeroImageResponseDTO>> Create(
            [FromForm] HeroImageType type,
            [FromForm] string? title,
            [FromForm] int? order,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new HeroImageCreateDTO
            {
                Type = type,
                Title = title,
                Order = order
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.CreateAsync(dto, file);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al crear la imagen: {ex.Message}" });
            }
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<HeroImageResponseDTO>> Update(
            int id,
            [FromForm] string? title,
            [FromForm] int? order,
            [FromForm] IFormFile? file)
        {
            var dto = new HeroImageUpdateDTO
            {
                Title = title,
                Order = order
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(id, dto, file);
                if (updated == null)
                    return NotFound(new { message = "Imagen no encontrada." });

                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al actualizar la imagen: {ex.Message}" });
            }
        }
        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                if (!deleted)
                    return NotFound(new { message = "Imagen no encontrada." });

                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        #region Endpoints de compatibilidad (para mantener compatibilidad con frontend)
        
        [HttpGet("slider")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<List<HeroImageResponseDTO>>> GetSlider()
        {
            var images = await _service.GetAllAsync(HeroImageType.Slider);
            return Ok(images);
        }
        
        [HttpPost("slider/upload")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<HeroImageResponseDTO>> UploadSlider(
            [FromForm] IFormFile file,
            [FromForm] string? title)
        {
            return await Create(HeroImageType.Slider, title, null, file);
        }
        
        [HttpPut("slider/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<HeroImageResponseDTO>> UpdateSlider(int id, [FromBody] HeroImageUpdateDTO updateDto)
        {
            var dto = new HeroImageUpdateDTO
            {
                Title = updateDto.Title,
                Order = updateDto.Order
            };

            return await Update(id, dto.Title, dto.Order, null);
        }
        
        [HttpPut("slider/update-file/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<HeroImageResponseDTO>> UpdateSliderFile(int id, [FromForm] IFormFile file)
        {
            var dto = new HeroImageUpdateDTO();
            return await Update(id, null, null, file);
        }
        
        [HttpDelete("slider/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> DeleteSlider(int id)
        {
            return await Delete(id);
        }
        
        [HttpGet("call-hero")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<HeroImageResponseDTO>> GetCallHeroImage()
        {
            var image = await _service.GetByTypeAsync(HeroImageType.Convocatorias);
            if (image == null)
            {
                return Ok(new HeroImageResponseDTO
                {
                    Id = 0,
                    Type = HeroImageType.Convocatorias,
                    ImageUrl = string.Empty,
                    Title = null,
                    Order = null
                });
            }
            return Ok(image);
        }
        
        [HttpPost("call-hero/update/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<ActionResult<HeroImageResponseDTO>> UpdateCallHeroImage(int id, [FromForm] IFormFile file)
        {
            if (id != 1)
                return BadRequest(new { message = "Solo se puede actualizar el registro con Id=1." });
            
            var existing = await _service.GetByTypeAsync(HeroImageType.Convocatorias);
            
            if (existing == null)
            {
                // Crear nuevo
                var createDto = new HeroImageCreateDTO
                {
                    Type = HeroImageType.Convocatorias
                };
                var created = await _service.CreateAsync(createDto, file);
                return Ok(created);
            }
            else
            {
                var updateDto = new HeroImageUpdateDTO();
                var updated = await _service.UpdateAsync(existing.Id, updateDto, file);
                return Ok(updated);
            }
        }
        
        [HttpDelete("call-hero/delete/{id:int}")]
        [ApiExplorerSettings(IgnoreApi = true)]
        public async Task<IActionResult> DeleteCallHeroImage(int id)
        {
            if (id != 1)
                return BadRequest(new { message = "Solo se puede eliminar el registro con Id=1." });

            var existing = await _service.GetByTypeAsync(HeroImageType.Convocatorias);
            if (existing == null || string.IsNullOrEmpty(existing.ImageUrl))
                return NotFound(new { message = "No hay imagen de fondo configurada para eliminar." });
            
            var cleared = await _service.ClearImageUrlAsync(existing.Id);
            if (cleared == null)
                return NotFound(new { message = "No se encontró la imagen." });

            return NoContent();
        }

        #endregion
    }
}


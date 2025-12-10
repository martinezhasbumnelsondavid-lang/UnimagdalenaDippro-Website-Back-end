using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs.Shared.StepResources;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.Shared.StepResources;

namespace dippro_website_backEnd.Controllers.Shared.StepResources
{
    [Route("api/[controller]")]
    [ApiController]
    public class StepResourcesController : ControllerBase
    {
        private readonly IStepResourceService _service;

        public StepResourcesController(IStepResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<List<StepResourceResponseDTO>>> GetAll(
            [FromQuery] StepResourceType? resourceType = null,
            [FromQuery] int? stepNumber = null)
        {
            var resources = await _service.GetAllAsync(resourceType, stepNumber);
            return Ok(resources);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<StepResourceResponseDTO>> GetById(int id)
        {
            var resource = await _service.GetByIdAsync(id);
            if (resource == null)
                return NotFound(new { message = "Recurso no encontrado." });

            return Ok(resource);
        }
        
        [HttpPost]
        public async Task<ActionResult<StepResourceResponseDTO>> Create(
            [FromForm] StepResourceType resourceType,
            [FromForm] int stepNumber,
            [FromForm] string title,
            [FromForm] string? iconName,
            [FromForm] IFormFile file,
            [FromForm] string? subtitle = null,
            [FromForm] string? description = null,
            [FromForm] string? tips = null,
            [FromForm] string? color = null,
            [FromForm] string? actions = null)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new StepResourceCreateDTO
            {
                ResourceType = resourceType,
                StepNumber = stepNumber,
                Title = title,
                IconName = iconName ?? "FileText"
            };

            StepResourceDetailCreateDTO? detailDto = null;
            if (resourceType == StepResourceType.PracticasProfesionales)
            {
                detailDto = new StepResourceDetailCreateDTO
                {
                    Subtitle = subtitle,
                    Description = description,
                    Tips = tips,
                    Color = color ?? "blue",
                    Actions = actions
                };
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.CreateAsync(dto, file, detailDto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al crear el recurso: {ex.Message}" });
            }
        }
        
        [HttpPut("{id:int}")]
        public async Task<ActionResult<StepResourceResponseDTO>> Update(
            int id,
            [FromForm] StepResourceType resourceType,
            [FromForm] int stepNumber,
            [FromForm] string title,
            [FromForm] string? iconName,
            [FromForm] IFormFile? file,
            [FromForm] string? subtitle = null,
            [FromForm] string? description = null,
            [FromForm] string? tips = null,
            [FromForm] string? color = null,
            [FromForm] string? actions = null)
        {
            var dto = new StepResourceUpdateDTO
            {
                ResourceType = resourceType,
                StepNumber = stepNumber,
                Title = title,
                IconName = iconName
            };

            StepResourceDetailUpdateDTO? detailDto = null;
            if (resourceType == StepResourceType.PracticasProfesionales)
            {
                detailDto = new StepResourceDetailUpdateDTO
                {
                    Subtitle = subtitle,
                    Description = description,
                    Tips = tips,
                    Color = color ?? "blue",
                    Actions = actions
                };
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(id, dto, file, detailDto);
                if (updated == null)
                    return NotFound(new { message = "Recurso no encontrado." });

                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"Error al actualizar el recurso: {ex.Message}" });
            }
        }
        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { message = "Recurso no encontrado." });

            return NoContent();
        }
    }
}


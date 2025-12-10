using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.ForCompanies.TutorGuide;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.TutorGuide;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.ForCompanies.TutorGuide
{
    [ApiController]
    [Route("api/[controller]")]
    public class TutorGuideResourcesController : ControllerBase
    {
        private readonly ITutorGuideResourceService _service;

        public TutorGuideResourcesController(ITutorGuideResourceService service)
        {
            _service = service;
        }
        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TutorGuideResourceResponseDTO>>> GetAll(
            [FromQuery] int? columnNumber = null,
            [FromQuery] ResourceType? resourceType = null)
        {
            var resources = await _service.GetAllAsync(columnNumber, resourceType);
            return Ok(resources);
        }
        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<TutorGuideResourceResponseDTO>> GetById(int id)
        {
            var resource = await _service.GetByIdAsync(id);
            if (resource == null)
                return NotFound();

            return Ok(resource);
        }

        #region Document Endpoints
        
        [HttpPost("documents")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TutorGuideResourceResponseDTO>> CreateDocument(
            [FromForm] string title,
            [FromForm] int columnNumber,
            [FromForm] string iconName,
            [FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { message = "Debe subir un archivo." });

            var dto = new TutorGuideDocumentCreateDTO
            {
                Title = title,
                ColumnNumber = columnNumber,
                IconName = iconName
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateDocumentAsync(dto, file);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("documents/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TutorGuideResourceResponseDTO>> UpdateDocument(
            int id,
            [FromForm] string title,
            [FromForm] int columnNumber,
            [FromForm] string iconName,
            [FromForm] IFormFile? file)
        {
            var dto = new TutorGuideDocumentUpdateDTO
            {
                Title = title,
                ColumnNumber = columnNumber,
                IconName = iconName
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateDocumentAsync(id, dto, file);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        
        [HttpDelete("documents/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteDocument(int id)
        {
            var deleted = await _service.DeleteDocumentAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        #endregion

        #region Video Endpoints
        
        [HttpPost("videos")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TutorGuideResourceResponseDTO>> CreateVideo(
            [FromForm] string title,
            [FromForm] int columnNumber,
            [FromForm] string videoUrl)
        {
            var dto = new TutorGuideVideoCreateDTO
            {
                Title = title,
                ColumnNumber = columnNumber,
                VideoUrl = videoUrl
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var created = await _service.CreateVideoAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        
        [HttpPut("videos/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ActionResult<TutorGuideResourceResponseDTO>> UpdateVideo(
            int id,
            [FromForm] string title,
            [FromForm] int columnNumber,
            [FromForm] string videoUrl)
        {
            var dto = new TutorGuideVideoUpdateDTO
            {
                Title = title,
                ColumnNumber = columnNumber,
                VideoUrl = videoUrl
            };

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var updated = await _service.UpdateVideoAsync(id, dto);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }
        
        [HttpDelete("videos/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> DeleteVideo(int id)
        {
            var deleted = await _service.DeleteVideoAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        #endregion
    }
}



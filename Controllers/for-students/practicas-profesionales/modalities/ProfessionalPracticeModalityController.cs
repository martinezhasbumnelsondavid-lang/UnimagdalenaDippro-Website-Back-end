using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfessionalPracticeModalityController : ControllerBase
    {
        private readonly IModalityService _modalityService;

        public ProfessionalPracticeModalityController(IModalityService modalityService)
        {
            _modalityService = modalityService;
        }

        // GET: api/ProfessionalPracticeModality
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _modalityService.GetByTypeAsync(ModalityType.ProfessionalPractice);
            return Ok(result);
        }

        // GET: api/ProfessionalPracticeModality/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var modality = await _modalityService.GetByIdAsync(id);
            if (modality == null)
                return NotFound();

            return Ok(modality);
        }

        // POST: api/ProfessionalPracticeModality
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromForm] ModalityCreateDTO dto, IFormFile? file)
        {
            dto.Type = ModalityType.ProfessionalPractice;
            var created = await _modalityService.CreateAsync(dto, file);
            return Ok(created);
        }

        // PUT: api/ProfessionalPracticeModality/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromForm] ModalityUpdateDTO dto, IFormFile? file)
        {
            dto.Type = ModalityType.ProfessionalPractice;
            var updated = await _modalityService.UpdateAsync(id, dto, file);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/ProfessionalPracticeModality/{id}
        [HttpDelete("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _modalityService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}


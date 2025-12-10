using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ModalityController : ControllerBase
    {
        private readonly IModalityService _modalityService;

        public ModalityController(IModalityService modalityService)
        {
            _modalityService = modalityService;
        }

        // GET: api/Modality/companies
        [HttpGet("companies")]
        public async Task<IActionResult> GetCompaniesModalities()
        {
            var result = await _modalityService.GetByTypeAsync(ModalityType.Companies);
            return Ok(result);
        }

        // GET: api/Modality/professional-practice
        [HttpGet("professional-practice")]
        public async Task<IActionResult> GetProfessionalPracticeModalities()
        {
            var result = await _modalityService.GetByTypeAsync(ModalityType.ProfessionalPractice);
            return Ok(result);
        }

        // GET: api/Modality/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var modality = await _modalityService.GetByIdAsync(id);
            if (modality == null)
                return NotFound();

            return Ok(modality);
        }

        // POST: api/Modality
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromForm] ModalityCreateDTO dto, IFormFile? file)
        {
            var created = await _modalityService.CreateAsync(dto, file);
            return Ok(created);
        }

        // PUT: api/Modality/{id}
        [HttpPut("{id}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromForm] ModalityUpdateDTO dto, IFormFile? file)
        {
            var updated = await _modalityService.UpdateAsync(id, dto, file);
            if (updated == null)
                return NotFound();

            return Ok(updated);
        }

        // DELETE: api/Modality/{id}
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
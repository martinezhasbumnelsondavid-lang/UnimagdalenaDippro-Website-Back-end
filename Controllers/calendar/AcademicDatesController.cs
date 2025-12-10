using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers.Calendar
{
    [ApiController]
    [Route("api/[controller]")]
    public class AcademicDatesController : ControllerBase
    {
        private readonly IAcademicDateService _service;

        public AcademicDatesController(IAcademicDateService service)
        {
            _service = service;
        }

        // GET: api/AcademicDates/companies
        [HttpGet("companies")]
        public async Task<IActionResult> GetCompaniesDates()
        {
            var dates = await _service.GetByTypeAsync(CalendarType.Companies);
            return Ok(dates);
        }

        // GET: api/AcademicDates/prepracticas
        [HttpGet("prepracticas")]
        public async Task<IActionResult> GetPrePracticasDates()
        {
            var dates = await _service.GetByTypeAsync(CalendarType.PrePracticas);
            return Ok(dates);
        }

        // GET: api/AcademicDates/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var academicDate = await _service.GetByIdAsync(id);
            return academicDate == null ? NotFound() : Ok(academicDate);
        }

        // POST: api/AcademicDates
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] AcademicDateCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var created = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/AcademicDates/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] AcademicDateUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateAsync(id, dto);
                return Ok(updated);
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/AcademicDates/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
        
        // GET: api/AcademicDates
        [HttpGet]
        public async Task<IActionResult> GetAcademicDates()
        {
            return await GetCompaniesDates();
        }
    }
}


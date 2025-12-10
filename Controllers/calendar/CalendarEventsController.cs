using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers.Calendar
{
    [ApiController]
    [Route("api/[controller]")]
    public class CalendarEventsController : ControllerBase
    {
        private readonly ICalendarEventService _service;

        public CalendarEventsController(ICalendarEventService service)
        {
            _service = service;
        }

        // GET: api/CalendarEvents/companies
        [HttpGet("companies")]
        public async Task<IActionResult> GetCompaniesEvents()
        {
            var events = await _service.GetByTypeAsync(CalendarType.Companies);
            return Ok(events);
        }

        // GET: api/CalendarEvents/prepracticas
        [HttpGet("prepracticas")]
        public async Task<IActionResult> GetPrePracticasEvents()
        {
            var events = await _service.GetByTypeAsync(CalendarType.PrePracticas);
            return Ok(events);
        }

        // GET: api/CalendarEvents/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var calendarEvent = await _service.GetByIdAsync(id);
            return calendarEvent == null ? NotFound() : Ok(calendarEvent);
        }

        // POST: api/CalendarEvents
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] CalendarEventCreateDTO dto)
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

        // PUT: api/CalendarEvents/{id}
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] CalendarEventUpdateDTO dto)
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

        // DELETE: api/CalendarEvents/{id}
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // Endpoints legacy para compatibilidad temporal
        // GET: api/CalendarEvents (redirige a companies)
        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            return await GetCompaniesEvents();
        }
    }
}


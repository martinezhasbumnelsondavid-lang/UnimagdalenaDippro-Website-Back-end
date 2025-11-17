using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarEventsController : ControllerBase
    {
        private readonly SliderDbContext _context;

        public CalendarEventsController(SliderDbContext context)
        {
            _context = context;
        }

        // ✅ GET: api/CalendarEvents
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalendarEventDto>>> GetCalendarEvents()
        {
            if (_context.CalendarEvents == null)
                return NotFound();

            var result = await _context.CalendarEvents
                .Select(e => new CalendarEventDto
                {
                    Id = e.Id,
                    Day = e.Day,
                    Month = e.Month,
                    Title = e.Title,
                    Description = e.Description,
                    Color = e.Color
                })
                .ToListAsync();

            return Ok(result);
        }

        // ✅ GET: api/CalendarEvents/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CalendarEventDto>> GetCalendarEvent(int id)
        {
            if (_context.CalendarEvents == null)
                return NotFound();

            var entity = await _context.CalendarEvents.FindAsync(id);
            if (entity == null)
                return NotFound();

            var dto = new CalendarEventDto
            {
                Id = entity.Id,
                Day = entity.Day,
                Month = entity.Month,
                Title = entity.Title,
                Description = entity.Description,
                Color = entity.Color
            };

            return Ok(dto);
        }

        // ✅ POST: api/CalendarEvents
        [HttpPost]
        public async Task<ActionResult<CalendarEventDto>> PostCalendarEvent(CalendarEventDto dto)
        {
            if (_context.CalendarEvents == null)
                return Problem("Entity set 'SliderDbContext.CalendarEvents' is null.");

            var entity = new CalendarEvent
            {
                Day = dto.Day,
                Month = dto.Month,
                Title = dto.Title,
                Description = dto.Description,
                Color = dto.Color
            };

            _context.CalendarEvents.Add(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            return CreatedAtAction(nameof(GetCalendarEvent), new { id = dto.Id }, dto);
        }

        // ✅ PUT: api/CalendarEvents/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCalendarEvent(int id, CalendarEventDto dto)
        {
            var existing = await _context.CalendarEvents.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Day = dto.Day;
            existing.Month = dto.Month;
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.Color = dto.Color;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ✅ DELETE: api/CalendarEvents/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCalendarEvent(int id)
        {
            if (_context.CalendarEvents == null)
                return NotFound();

            var entity = await _context.CalendarEvents.FindAsync(id);
            if (entity == null)
                return NotFound();

            _context.CalendarEvents.Remove(entity);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
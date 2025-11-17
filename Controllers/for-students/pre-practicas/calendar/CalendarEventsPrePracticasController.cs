using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CalendarEventsPrePracticasController : ControllerBase
    {
        private readonly SliderDbContext _context;
        
        public CalendarEventsPrePracticasController(SliderDbContext context)
        {
            _context = context;
        }
        
        // GET: api/CalendarEventsPrePracticas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CalendarEventPrePracticasDto>>> GetCalendarEvents()
        {
            if (_context.CalendarEventsPrePracticas == null)
                return NotFound();

            var events = await _context.CalendarEventsPrePracticas
                .Select(e => new CalendarEventPrePracticasDto
                {
                    IdDto = e.Id,
                    DayDto = e.Day,
                    MonthDto = e.Month,
                    TitleDto = e.Title,
                    DescriptionDto = e.Description,
                    ColorDto = e.Color
                })
                .ToListAsync();

            return Ok(events);
        }
        
        // GET: api/CalendarEventsPrePracticas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<CalendarEventPrePracticasDto>> GetCalendarEvent(int id)
        {
            if (_context.CalendarEventsPrePracticas == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEventsPrePracticas.FindAsync(id);
            if (calendarEvent == null)
                return NotFound();

            var dto = new CalendarEventPrePracticasDto
            {
                IdDto = calendarEvent.Id,
                DayDto = calendarEvent.Day,
                MonthDto = calendarEvent.Month,
                TitleDto = calendarEvent.Title,
                DescriptionDto = calendarEvent.Description,
                ColorDto = calendarEvent.Color
            };

            return Ok(dto);
        }
        
        // POST: api/CalendarEventsPrePracticas
        [HttpPost]
        public async Task<ActionResult<CalendarEventPrePracticasDto>> PostCalendarEvent([FromBody] CalendarEventPrePracticasDto dto)
        {
            if (_context.CalendarEventsPrePracticas == null)
                return Problem("Entity set 'SliderDbContext.CalendarEventsPrePracticas' is null.");

            var entity = new CalendarEventPrePracticas
            {
                Day = dto.DayDto,
                Month = dto.MonthDto,
                Title = dto.TitleDto,
                Description = dto.DescriptionDto,
                Color = dto.ColorDto
            };

            _context.CalendarEventsPrePracticas.Add(entity);
            await _context.SaveChangesAsync();

            dto.IdDto = entity.Id;

            return CreatedAtAction(nameof(GetCalendarEvent), new { id = dto.IdDto }, dto);
        }
        
        // PUT: api/CalendarEventsPrePracticas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCalendarEvent(int id, [FromBody] CalendarEventPrePracticasDto dto)
        {
            if (id != dto.IdDto)
                return BadRequest();

            var existing = await _context.CalendarEventsPrePracticas.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Day = dto.DayDto;
            existing.Month = dto.MonthDto;
            existing.Title = dto.TitleDto;
            existing.Description = dto.DescriptionDto;
            existing.Color = dto.ColorDto;

            _context.Entry(existing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CalendarEventExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }
        
        // DELETE: api/CalendarEventsPrePracticas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCalendarEvent(int id)
        {
            if (_context.CalendarEventsPrePracticas == null)
                return NotFound();

            var calendarEvent = await _context.CalendarEventsPrePracticas.FindAsync(id);
            if (calendarEvent == null)
                return NotFound();

            _context.CalendarEventsPrePracticas.Remove(calendarEvent);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
        private bool CalendarEventExists(int id)
        {
            return (_context.CalendarEventsPrePracticas?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
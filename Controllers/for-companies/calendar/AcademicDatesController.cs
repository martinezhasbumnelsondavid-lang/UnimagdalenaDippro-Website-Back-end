using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicDatesController : ControllerBase
    {
        private readonly SliderDbContext _context;

        public AcademicDatesController(SliderDbContext context)
        {
            _context = context;
        }

        // GET: api/AcademicDates
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AcademicDateDto>>> GetAcademicDates()
        {
            if (_context.AcademicDates == null)
                return NotFound();
            
            var result = await _context.AcademicDates
                .Select(d => new AcademicDateDto
                {
                    Id = d.Id,
                    Description = d.Description,
                    DateValue = d.DateValue
                })
                .ToListAsync();

            return Ok(result);
        }

        // GET: api/AcademicDates/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AcademicDateDto>> GetAcademicDate(int id)
        {
            if (_context.AcademicDates == null)
                return NotFound();
            
            var academicDate = await _context.AcademicDates.FindAsync(id);

            if (academicDate == null)
                return NotFound();

            var dto = new AcademicDateDto
            {
                Id = academicDate.Id,
                Description = academicDate.Description,
                DateValue = academicDate.DateValue
            };

            return Ok(dto);
        }

        // POST: api/AcademicDates
        [HttpPost]
        public async Task<ActionResult<AcademicDateDto>> PostAcademicDate(AcademicDateDto dto)
        {
            if (_context.AcademicDates == null)
                return Problem("Entity set 'SliderDbContext.AcademicDates' is null.");

            var entity = new AcademicDate
            {
                Description = dto.Description,
                DateValue = dto.DateValue
            };
            
            _context.AcademicDates.Add(entity);
            await _context.SaveChangesAsync();
            
            dto.Id = entity.Id;

            return CreatedAtAction(nameof(GetAcademicDate), new { id = dto.Id }, dto);
        }

        // PUT: api/AcademicDates/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAcademicDate(int id, AcademicDateDto dto)
        {
            var existing = await _context.AcademicDates.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Description = dto.Description;
            existing.DateValue = dto.DateValue;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/AcademicDates/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAcademicDate(int id)
        {
            if (_context.AcademicDates == null)
                return NotFound();
            
            var academicDate = await _context.AcademicDates.FindAsync(id);
            if (academicDate == null)
            {
                return NotFound();
            }

            _context.AcademicDates.Remove(academicDate);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcademicDatesPrePracticasController : ControllerBase
    {
        private readonly SliderDbContext _context;

        public AcademicDatesPrePracticasController(SliderDbContext context)
        {
            _context = context;
        }

        // GET: api/AcademicDatesPrePracticas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AcademicDatePrePracticasDto>>> GetAcademicDates()
        {
            if (_context.AcademicDatesPrePracticas == null)
                return NotFound();

            var dates = await _context.AcademicDatesPrePracticas
                .Select(a => new AcademicDatePrePracticasDto
                {
                    IdDto = a.Id,
                    DescriptionDto = a.Description,
                    DateValueDto = a.DateValue
                })
                .ToListAsync();

            return Ok(dates);
        }

        // GET: api/AcademicDatesPrePracticas/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<AcademicDatePrePracticasDto>> GetAcademicDate(int id)
        {
            if (_context.AcademicDatesPrePracticas == null)
                return NotFound();

            var academicDate = await _context.AcademicDatesPrePracticas.FindAsync(id);

            if (academicDate == null)
                return NotFound();

            var dto = new AcademicDatePrePracticasDto
            {
                IdDto = academicDate.Id,
                DescriptionDto = academicDate.Description,
                DateValueDto = academicDate.DateValue
            };

            return Ok(dto);
        }

        // POST: api/AcademicDatesPrePracticas
        [HttpPost]
        public async Task<ActionResult<AcademicDatePrePracticasDto>> PostAcademicDate([FromBody] AcademicDatePrePracticasDto dto)
        {
            if (_context.AcademicDatesPrePracticas == null)
                return Problem("Entity set 'SliderDbContext.AcademicDatesPrePracticas' is null.");

            var entity = new AcademicDatePrePracticas
            {
                Description = dto.DescriptionDto,
                DateValue = dto.DateValueDto
            };

            _context.AcademicDatesPrePracticas.Add(entity);
            await _context.SaveChangesAsync();

            dto.IdDto = entity.Id;

            return CreatedAtAction(nameof(GetAcademicDate), new { id = dto.IdDto }, dto);
        }

        // PUT: api/AcademicDatesPrePracticas/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAcademicDate(int id, [FromBody] AcademicDatePrePracticasDto dto)
        {
            if (id != dto.IdDto)
                return BadRequest();

            var existing = await _context.AcademicDatesPrePracticas.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.Description = dto.DescriptionDto;
            existing.DateValue = dto.DateValueDto;

            _context.Entry(existing).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AcademicDateExists(id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        // DELETE: api/AcademicDatesPrePracticas/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAcademicDate(int id)
        {
            if (_context.AcademicDatesPrePracticas == null)
                return NotFound();

            var academicDate = await _context.AcademicDatesPrePracticas.FindAsync(id);
            if (academicDate == null)
                return NotFound();

            _context.AcademicDatesPrePracticas.Remove(academicDate);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool AcademicDateExists(int id)
        {
            return (_context.AcademicDatesPrePracticas?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}
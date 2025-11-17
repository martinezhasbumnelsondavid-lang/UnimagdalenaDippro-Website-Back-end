using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Dtos;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private const int SingletonId = 1;

        public StatisticsController(SliderDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<StatisticsDto>> GetStatistics()
        {
            var stats = await _context.Statistics.FirstOrDefaultAsync();

            if (stats == null)
            {
                stats = new Statistics { Id = SingletonId };
                _context.Statistics.Add(stats);
                await _context.SaveChangesAsync();
            }

            var dto = new StatisticsDto
            {
                IdDto = stats.Id,
                EmpresasAliadasDto = stats.EmpresasAliadas,
                TasaExitoDto = stats.TasaExito,
                EstudiantesAnioDto = stats.EstudiantesAnio,
                VinculacionLaboralDto = stats.VinculacionLaboral
            };
            
            return Ok(dto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatistics(int id, StatisticsDto updatedDto)
        {
            if (id != SingletonId || updatedDto.IdDto != SingletonId)
            {
                return BadRequest("Solo se permite actualizar el registro Singleton (ID: 1).");
            }

            var existing = await _context.Statistics.FindAsync(SingletonId);
            if (existing == null)
                return NotFound();
            
            existing.EmpresasAliadas = updatedDto.EmpresasAliadasDto;
            existing.TasaExito = updatedDto.TasaExitoDto;
            existing.EstudiantesAnio = updatedDto.EstudiantesAnioDto;
            existing.VinculacionLaboral = updatedDto.VinculacionLaboralDto;
            
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Statistics.Any(s => s.Id == SingletonId))
                {
                    return NotFound();
                }

                throw;
            }

            return NoContent();
        }
    }
}
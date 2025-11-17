using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CallStatisticsController : ControllerBase
    {
        private readonly SliderDbContext _context;

        public CallStatisticsController(SliderDbContext context)
        {
            _context = context;
        }

        // GET: api/CallStatistics
        [HttpGet]
        public async Task<ActionResult<CallStatistics>> GetStatistics()
        {
            var stats = await _context.CallStatistics.FirstOrDefaultAsync(s => s.Id == 1);

            if (stats == null)
            {
                stats = new CallStatistics();
                _context.CallStatistics.Add(stats);
                await _context.SaveChangesAsync();
            }

            return stats;
        }

        // PUT: api/CallStatistics/1
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatistics(int id, CallStatistics updatedStats)
        {
            if (id != 1 || updatedStats.Id != 1)
            {
                return BadRequest("Solo se puede actualizar el registro de estadísticas con Id=1.");
            }
            
            _context.Entry(updatedStats).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.CallStatistics.Any(e => e.Id == 1))
                {
                    return NotFound("El registro de estadísticas no existe.");
                }
                throw;
            }

            return NoContent();
        }
    }
}
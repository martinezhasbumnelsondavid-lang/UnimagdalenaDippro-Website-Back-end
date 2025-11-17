using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployabilityStatController : ControllerBase
    {
        private readonly SliderDbContext _context;
        private const int SingletonId = 1;

        public EmployabilityStatController(SliderDbContext context)
        {
            _context = context;
        }
        
        [HttpGet]
        public async Task<ActionResult<EmployabilityStat>> GetStatistics()
        {
            var stats = await _context.EmployabilityStatistics.FirstOrDefaultAsync();

            if (stats == null)
            {
                stats = new EmployabilityStat { Id = SingletonId };
                _context.EmployabilityStatistics.Add(stats);
                await _context.SaveChangesAsync();
            }

            return Ok(stats);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStatistics(int id, EmployabilityStat updatedStats)
        {
            if (id != SingletonId)
                return BadRequest("Solo se permite actualizar el registro Singleton (ID: 1).");

            var existingStats = await _context.EmployabilityStatistics.FirstOrDefaultAsync(s => s.Id == SingletonId);
            if (existingStats == null)
                return NotFound("No se encontró el registro Singleton.");
            
            existingStats.EmpresasAliadas = updatedStats.EmpresasAliadas;
            existingStats.Empleabilidad = updatedStats.Empleabilidad;
            existingStats.EstudiantesEnPracticas = updatedStats.EstudiantesEnPracticas;
            existingStats.SatisfaccionPromedio = updatedStats.SatisfaccionPromedio;

            await _context.SaveChangesAsync();

            return Ok(existingStats);
        }
    }
}


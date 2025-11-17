using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dippro_website_backEnd.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConvocatoriasController : ControllerBase
    {
        private readonly SliderDbContext _context;

        public ConvocatoriasController(SliderDbContext context)
        {
            _context = context;
        }
        
        // GET: api/convocatorias
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Convocatoria>>> GetConvocatorias()
        {
            return await _context.Convocatorias.ToListAsync();
        }
        
        // GET: api/convocatorias/getById/{id}
        [HttpGet("getbyid/{id}")]
        public async Task<ActionResult<Convocatoria>> GetConvocatoria(int id)
        {
            if (_context.Convocatorias == null)
            {
                return NotFound();
            }
            var convocatoria = await _context.Convocatorias.FindAsync(id);

            if (convocatoria == null)
            {
                return NotFound();
            }

            return convocatoria;
        }
        
        // POST: api/convocatorias/create
        [HttpPost("create")]
        public async Task<ActionResult<Convocatoria>> PostConvocatoria(Convocatoria convocatoria)
        {
            if (_context.Convocatorias == null)
            {
                return Problem("Entity set 'SliderDbContext.Convocatorias' is null.");
            }
            
            convocatoria.Id = 0; 
            _context.Convocatorias.Add(convocatoria);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetConvocatoria), new { id = convocatoria.Id }, convocatoria);
        }
        
        // PUT: api/convocatorias/update/{id}
        [HttpPut("update/{id}")]
        public async Task<IActionResult> PutConvocatoria(int id, Convocatoria convocatoria)
        {
            if (id != convocatoria.Id)
            {
                return BadRequest();
            }

            _context.Entry(convocatoria).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Convocatorias.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }
        
        // DELETE: api/convocatorias/delete/{id}
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteConvocatoria(int id)
        {
            if (_context.Convocatorias == null)
            {
                return NotFound();
            }
            var convocatoria = await _context.Convocatorias.FindAsync(id);
            if (convocatoria == null)
            {
                return NotFound();
            }

            _context.Convocatorias.Remove(convocatoria);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers.Convocatorias
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConvocatoriasController : ControllerBase
    {
        private readonly IConvocatoriaService _service;

        public ConvocatoriasController(IConvocatoriaService service)
        {
            _service = service;
        }

        // GET: api/Convocatorias
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var convocatorias = await _service.GetAllAsync();
            return Ok(convocatorias);
        }

        // GET: api/Convocatorias/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var convocatoria = await _service.GetByIdAsync(id);
            return convocatoria == null ? NotFound() : Ok(convocatoria);
        }

        // POST: api/Convocatorias/create
        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] ConvocatoriaCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var convocatoria = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = convocatoria.Id }, convocatoria);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/Convocatorias/update/{id}
        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] ConvocatoriaUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var convocatoria = await _service.UpdateAsync(id, dto);
                return Ok(convocatoria);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/Convocatorias/delete/{id}
        [HttpDelete("delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        // POST: api/Convocatorias/update-expired
        [HttpPost("update-expired")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> UpdateExpiredConvocatorias()
        {
            try
            {
                var updatedCount = await _service.UpdateExpiredConvocatoriasAsync();
                return Ok(new { 
                    message = $"Se actualizaron {updatedCount} convocatoria(s) a estado 'Cerrada'.",
                    updatedCount = updatedCount
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}


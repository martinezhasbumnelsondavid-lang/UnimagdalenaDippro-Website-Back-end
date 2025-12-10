using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers.Convocatorias
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProgramasRequeridosController : ControllerBase
    {
        private readonly IProgramaRequeridoService _service;

        public ProgramasRequeridosController(IProgramaRequeridoService service)
        {
            _service = service;
        }

        // GET: api/ProgramasRequeridos
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var programas = await _service.GetAllAsync();
            return Ok(programas);
        }

        // GET: api/ProgramasRequeridos/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var programa = await _service.GetByIdAsync(id);
            return programa == null ? NotFound() : Ok(programa);
        }

        // POST: api/ProgramasRequeridos/create
        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] ProgramaRequeridoCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var programa = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = programa.Id }, programa);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/ProgramasRequeridos/update/{id}
        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] ProgramaRequeridoUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var programa = await _service.UpdateAsync(id, dto);
                return Ok(programa);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // DELETE: api/ProgramasRequeridos/delete/{id}
        [HttpDelete("delete/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var deleted = await _service.DeleteAsync(id);
                return deleted ? NoContent() : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}


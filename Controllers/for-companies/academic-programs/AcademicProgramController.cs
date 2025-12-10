using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AcademicProgramController : ControllerBase
    {
        private readonly IAcademicProgramService _service;

        public AcademicProgramController(IAcademicProgramService service)
        {
            _service = service;
        }
        
        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var programs = await _service.GetAllAsync();
            return Ok(programs);
        }
        
        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var program = await _service.GetByIdAsync(id);
            return program == null ? NotFound() : Ok(program);
        }
        
        // CREATE
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] AcademicProgramCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var program = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = program.Id }, program);
        }
        
        // UPDATE
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] AcademicProgramUpdateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var program = await _service.UpdateAsync(id, dto);
                return Ok(program);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }
        
        // DELETE
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
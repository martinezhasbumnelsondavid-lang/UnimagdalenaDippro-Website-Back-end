using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FacultyController : ControllerBase
    {
        private readonly IFacultyService _service;

        public FacultyController(IFacultyService service)
        {
            _service = service;
        }
        
        // GET ALL
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var faculties = await _service.GetAllAsync();
            return Ok(faculties);
        }
        
        // GET BY ID
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var faculty = await _service.GetByIdAsync(id);
            return faculty == null ? NotFound() : Ok(faculty);
        }
        
        // CREATE
        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] FacultyCreateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var faculty = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = faculty.Id }, faculty);
        }
        
        // UPDATE
        [HttpPut("{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] FacultyUpdateDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var faculty = await _service.UpdateAsync(id, dto);
                return Ok(faculty);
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
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestimonyCompaniesController : ControllerBase
    {
        private readonly ITestimonyCompanyService _service;

        public TestimonyCompaniesController(ITestimonyCompanyService service)
        {
            _service = service;
        }

        // GET: api/TestimonyCompanies
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var companies = await _service.GetAllAsync();
            return Ok(companies);
        }

        // GET: api/TestimonyCompanies/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var company = await _service.GetByIdAsync(id);
            return company == null ? NotFound() : Ok(company);
        }

        // POST: api/TestimonyCompanies/create
        [HttpPost("create")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Create([FromBody] TestimonyCompanyCreateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var company = await _service.CreateAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = company.Id }, company);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // PUT: api/TestimonyCompanies/update/{id}
        [HttpPut("update/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Update(int id, [FromBody] TestimonyCompanyUpdateDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var company = await _service.UpdateAsync(id, dto);
                return Ok(company);
            }
            catch (Exception ex)
            {
                if (ex.Message.Contains("no encontrada"))
                    return NotFound(new { message = ex.Message });
                return BadRequest(new { message = ex.Message });
            }
        }

        // DELETE: api/TestimonyCompanies/delete/{id}
        [HttpDelete("delete/{id:int}")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _service.DeleteAsync(id);
                if (!result)
                    return NotFound(new { message = "Compañía no encontrada" });
                return NoContent();
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}


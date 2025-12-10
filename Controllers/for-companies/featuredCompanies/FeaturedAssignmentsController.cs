using Microsoft.AspNetCore.Authorization;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies;
using Microsoft.AspNetCore.Mvc;

namespace dippro_website_backEnd.Controllers.ForCompanies.FeaturedCompanies
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeaturedAssignmentsController : ControllerBase
    {
        private readonly IFeaturedAssignmentService _service;

        public FeaturedAssignmentsController(IFeaturedAssignmentService service)
        {
            _service = service;
        }

        // GET api/FeaturedAssignments/period/5
        [HttpGet("period/{periodId:int}")]
        public async Task<ActionResult<FeaturedCompaniesPublicDTO>> GetByPeriod(int periodId)
        {
            var result = await _service.GetByPeriodAsync(periodId);
            return Ok(result);
        }

        // GET api/FeaturedAssignments/current
        [HttpGet("current")]
        public async Task<ActionResult<FeaturedCompaniesPublicDTO>> GetCurrent()
        {
            var result = await _service.GetCurrentAsync();
            if (result == null) return NotFound();
            return Ok(result);
        }

        // POST api/FeaturedAssignments/top
        [HttpPost("top")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SetTopCompany([FromBody] FeaturedTopCompanyAssignmentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.SetTopCompanyAsync(dto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // POST api/FeaturedAssignments/companies
        [HttpPost("companies")]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<IActionResult> SetFeaturedCompanies([FromBody] FeaturedCompaniesAssignmentDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                await _service.SetFeaturedCompaniesAsync(dto);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}



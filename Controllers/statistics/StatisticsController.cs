using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers.Statistics
{
    [ApiController]
    [Route("api/[controller]")]
    public class StatisticsController : ControllerBase
    {
        private readonly IStatisticService _service;

        public StatisticsController(IStatisticService service)
        {
            _service = service;
        }

        // GET: api/Statistics/general
        [HttpGet("general")]
        public async Task<IActionResult> GetGeneralStatistics()
        {
            var statistics = await _service.GetGeneralStatisticsAsync();
            return Ok(statistics);
        }

        // PUT: api/Statistics/general
        [HttpPut("general")]
        public async Task<IActionResult> UpdateGeneralStatistics([FromBody] GeneralStatisticsResponseDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateGeneralStatisticsAsync(dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Statistics/employability
        [HttpGet("employability")]
        public async Task<IActionResult> GetEmployabilityStatistics()
        {
            var statistics = await _service.GetEmployabilityStatisticsAsync();
            return Ok(statistics);
        }

        // PUT: api/Statistics/employability
        [HttpPut("employability")]
        public async Task<IActionResult> UpdateEmployabilityStatistics([FromBody] EmployabilityStatisticsResponseDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateEmployabilityStatisticsAsync(dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // GET: api/Statistics/call
        [HttpGet("call")]
        public async Task<IActionResult> GetCallStatistics()
        {
            var statistics = await _service.GetCallStatisticsAsync();
            return Ok(statistics);
        }

        // PUT: api/Statistics/call
        [HttpPut("call")]
        public async Task<IActionResult> UpdateCallStatistics([FromBody] CallStatisticsResponseDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updated = await _service.UpdateCallStatisticsAsync(dto);
                return Ok(updated);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        
        // GET: api/Statistics (redirige a general)
        [HttpGet]
        public async Task<IActionResult> GetStatistics()
        {
            return await GetGeneralStatistics();
        }

        // PUT: api/Statistics/{id} (redirige a general)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateStatistics(int id, [FromBody] GeneralStatisticsResponseDTO dto)
        {
            dto.Id = id;
            return await UpdateGeneralStatistics(dto);
        }
    }
}


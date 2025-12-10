using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers.Calendar
{
    [ApiController]
    [Route("api/[controller]")]
    [Obsolete("Use AcademicDatesController ")]
    public class AcademicDatesPrePracticasController : ControllerBase
    {
        private readonly IAcademicDateService _service;

        public AcademicDatesPrePracticasController(IAcademicDateService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAcademicDates()
        {
            var dates = await _service.GetByTypeAsync(CalendarType.PrePracticas);
            return Ok(dates);
        }
    }
}


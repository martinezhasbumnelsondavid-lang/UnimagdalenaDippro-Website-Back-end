using Microsoft.AspNetCore.Mvc;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Controllers.Calendar
{
    [ApiController]
    [Route("api/[controller]")]
    [Obsolete("Use CalendarEventsController with /prepracticas endpoint")]
    public class CalendarEventsPrePracticasController : ControllerBase
    {
        private readonly ICalendarEventService _service;

        public CalendarEventsPrePracticasController(ICalendarEventService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCalendarEvents()
        {
            var events = await _service.GetByTypeAsync(CalendarType.PrePracticas);
            return Ok(events);
        }
    }
}


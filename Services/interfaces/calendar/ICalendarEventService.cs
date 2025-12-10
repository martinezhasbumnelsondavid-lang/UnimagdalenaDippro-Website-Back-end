using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Services.Interfaces
{
    public interface ICalendarEventService
    {
        Task<List<CalendarEventResponseDTO>> GetByTypeAsync(CalendarType type);
        Task<CalendarEventResponseDTO?> GetByIdAsync(int id);
        Task<CalendarEventResponseDTO> CreateAsync(CalendarEventCreateDTO dto);
        Task<CalendarEventResponseDTO> UpdateAsync(int id, CalendarEventUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}


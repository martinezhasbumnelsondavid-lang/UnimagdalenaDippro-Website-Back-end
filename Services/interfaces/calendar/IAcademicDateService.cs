using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Services.Interfaces
{
    public interface IAcademicDateService
    {
        Task<List<AcademicDateResponseDTO>> GetByTypeAsync(CalendarType type);
        Task<AcademicDateResponseDTO?> GetByIdAsync(int id);
        Task<AcademicDateResponseDTO> CreateAsync(AcademicDateCreateDTO dto);
        Task<AcademicDateResponseDTO> UpdateAsync(int id, AcademicDateUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}


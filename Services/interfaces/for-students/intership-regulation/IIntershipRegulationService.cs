using dippro_website_backEnd.DTOs.ForStudents.IntershipRegulations;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.ForStudents.IntershipRegulation
{
    public interface IIntershipRegulationService
    {
        Task<List<IntershipRegulationResponseDTO>> GetAllAsync(int? columnNumber = null);
        Task<IntershipRegulationResponseDTO?> GetByIdAsync(int id);
        Task<IntershipRegulationResponseDTO> CreateAsync(IntershipRegulationCreateDTO dto, IFormFile file);
        Task<IntershipRegulationResponseDTO?> UpdateAsync(int id, IntershipRegulationUpdateDTO dto, IFormFile? file);
        Task<bool> DeleteAsync(int id);
    }
}


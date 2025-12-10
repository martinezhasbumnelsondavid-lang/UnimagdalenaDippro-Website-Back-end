using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Services.Interfaces
{
    public interface IModalityService
    {
        Task<List<ModalityResponseDTO>> GetByTypeAsync(ModalityType type);
        Task<ModalityResponseDTO?> GetByIdAsync(int id);
        Task<ModalityResponseDTO> CreateAsync(ModalityCreateDTO dto, IFormFile? file);
        Task<ModalityResponseDTO?> UpdateAsync(int id, ModalityUpdateDTO dto, IFormFile? file);
        Task<bool> DeleteAsync(int id);
    }
}



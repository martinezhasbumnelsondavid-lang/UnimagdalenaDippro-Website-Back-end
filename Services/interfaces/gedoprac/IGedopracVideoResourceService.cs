using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Services.Interfaces.Gedoprac
{
    public interface IGedopracVideoResourceService
    {
        Task<List<GedopracVideoResourceResponseDTO>> GetAllAsync(GedopracCardType? cardType = null);
        Task<GedopracVideoResourceResponseDTO?> GetByIdAsync(int id);
        Task<GedopracVideoResourceResponseDTO> CreateAsync(GedopracVideoResourceCreateDTO dto);
        Task<GedopracVideoResourceResponseDTO?> UpdateAsync(int id, GedopracVideoResourceUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}


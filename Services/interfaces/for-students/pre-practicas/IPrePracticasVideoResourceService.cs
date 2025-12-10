using dippro_website_backEnd.DTOs.PrePracticas;

namespace dippro_website_backEnd.Services.Interfaces.PrePracticas
{
    public interface IPrePracticasVideoResourceService
    {
        Task<List<PrePracticasVideoResourceResponseDTO>> GetAllAsync();
        Task<PrePracticasVideoResourceResponseDTO?> GetByIdAsync(int id);
        Task<PrePracticasVideoResourceResponseDTO> CreateAsync(PrePracticasVideoResourceCreateDTO dto);
        Task<PrePracticasVideoResourceResponseDTO?> UpdateAsync(int id, PrePracticasVideoResourceUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}


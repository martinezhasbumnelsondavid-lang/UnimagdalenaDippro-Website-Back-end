using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.PrePracticas
{
    public interface IPrePracticasDocumentResourceService
    {
        Task<List<PrePracticasDocumentResourceResponseDTO>> GetAllAsync(PrePracticasDocumentResourceType? resourceType = null);
        Task<PrePracticasDocumentResourceResponseDTO?> GetByIdAsync(int id);
        Task<PrePracticasDocumentResourceResponseDTO> CreateAsync(PrePracticasDocumentResourceCreateDTO dto, IFormFile file);
        Task<PrePracticasDocumentResourceResponseDTO?> UpdateAsync(int id, PrePracticasDocumentResourceUpdateDTO dto, IFormFile? file);
        Task<bool> DeleteAsync(int id);
    }
}


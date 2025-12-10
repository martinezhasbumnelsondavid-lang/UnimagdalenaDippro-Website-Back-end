using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.Gedoprac
{
    public interface IGedopracDocumentResourceService
    {
        Task<List<GedopracDocumentResourceResponseDTO>> GetAllAsync(GedopracCardType? cardType = null, GedopracDocumentCategory? category = null);
        Task<GedopracDocumentResourceResponseDTO?> GetByIdAsync(int id);
        Task<GedopracDocumentResourceResponseDTO> CreateAsync(GedopracDocumentResourceCreateDTO dto, IFormFile file);
        Task<GedopracDocumentResourceResponseDTO?> UpdateAsync(int id, GedopracDocumentResourceUpdateDTO dto, IFormFile? file);
        Task<bool> DeleteAsync(int id);
    }
}


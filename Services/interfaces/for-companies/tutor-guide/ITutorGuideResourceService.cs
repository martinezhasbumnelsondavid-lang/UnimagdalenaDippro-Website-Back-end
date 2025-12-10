using dippro_website_backEnd.DTOs.ForCompanies.TutorGuide;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.ForCompanies.TutorGuide
{
    public interface ITutorGuideResourceService
    {
        Task<List<TutorGuideResourceResponseDTO>> GetAllAsync(int? columnNumber = null, ResourceType? resourceType = null);
        Task<TutorGuideResourceResponseDTO?> GetByIdAsync(int id);
        
        // Document operations
        Task<TutorGuideResourceResponseDTO> CreateDocumentAsync(TutorGuideDocumentCreateDTO dto, IFormFile file);
        Task<TutorGuideResourceResponseDTO?> UpdateDocumentAsync(int id, TutorGuideDocumentUpdateDTO dto, IFormFile? file);
        Task<bool> DeleteDocumentAsync(int id);
        
        // Video operations
        Task<TutorGuideResourceResponseDTO> CreateVideoAsync(TutorGuideVideoCreateDTO dto);
        Task<TutorGuideResourceResponseDTO?> UpdateVideoAsync(int id, TutorGuideVideoUpdateDTO dto);
        Task<bool> DeleteVideoAsync(int id);
    }
}



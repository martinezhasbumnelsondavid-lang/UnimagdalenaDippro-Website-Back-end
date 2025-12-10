using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.Shared.HeroImages
{
    public interface IHeroImageService
    {
        Task<List<HeroImageResponseDTO>> GetAllAsync(HeroImageType? type = null);
        Task<HeroImageResponseDTO?> GetByIdAsync(int id);
        Task<HeroImageResponseDTO?> GetByTypeAsync(HeroImageType type); // Para obtener la única imagen de Convocatorias
        Task<HeroImageResponseDTO> CreateAsync(HeroImageCreateDTO dto, IFormFile file);
        Task<HeroImageResponseDTO?> UpdateAsync(int id, HeroImageUpdateDTO dto, IFormFile? file);
        Task<HeroImageResponseDTO?> ClearImageUrlAsync(int id);
        Task<bool> DeleteAsync(int id);
    }
}


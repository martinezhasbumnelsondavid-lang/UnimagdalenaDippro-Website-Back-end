using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;

namespace dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies
{
    public interface IFeaturedPeriodService
    {
        Task<List<FeaturedPeriodResponseDTO>> GetAllAsync();
        Task<FeaturedPeriodResponseDTO?> GetByIdAsync(int id);
        Task<FeaturedPeriodResponseDTO> CreateAsync(FeaturedPeriodCreateDTO dto);
        Task<FeaturedPeriodResponseDTO?> UpdateAsync(int id, FeaturedPeriodUpdateDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<FeaturedPeriodResponseDTO?> GetCurrentAsync();
    }
}



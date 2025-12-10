using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies
{
    public interface IAllyCompanyService
    {
        Task<List<AllyCompanyResponseDTO>> GetAllAsync();
        Task<AllyCompanyResponseDTO?> GetByIdAsync(int id);
        Task<AllyCompanyResponseDTO> CreateAsync(AllyCompanyCreateDTO dto, IFormFile? logoFile);
        Task<AllyCompanyResponseDTO?> UpdateAsync(int id, AllyCompanyUpdateDTO dto, IFormFile? logoFile);
        Task<bool> DeleteAsync(int id);
    }
}



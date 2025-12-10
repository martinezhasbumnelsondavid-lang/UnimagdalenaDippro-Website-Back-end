using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;

namespace dippro_website_backEnd.Services.Interfaces.ForCompanies.FeaturedCompanies
{
    public interface IFeaturedAssignmentService
    {
        Task<FeaturedCompaniesPublicDTO> GetByPeriodAsync(int periodId);
        Task<FeaturedCompaniesPublicDTO?> GetCurrentAsync();
        Task SetTopCompanyAsync(FeaturedTopCompanyAssignmentDTO dto);
        Task SetFeaturedCompaniesAsync(FeaturedCompaniesAssignmentDTO dto);
    }
}



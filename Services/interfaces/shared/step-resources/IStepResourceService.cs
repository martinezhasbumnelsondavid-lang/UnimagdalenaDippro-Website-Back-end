using dippro_website_backEnd.DTOs.Shared.StepResources;
using dippro_website_backEnd.Models;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.Shared.StepResources
{
    public interface IStepResourceService
    {
        Task<List<StepResourceResponseDTO>> GetAllAsync(StepResourceType? resourceType = null, int? stepNumber = null);
        Task<StepResourceResponseDTO?> GetByIdAsync(int id);
        Task<StepResourceResponseDTO> CreateAsync(StepResourceCreateDTO dto, IFormFile file, StepResourceDetailCreateDTO? detailDto = null);
        Task<StepResourceResponseDTO?> UpdateAsync(int id, StepResourceUpdateDTO dto, IFormFile? file, StepResourceDetailUpdateDTO? detailDto = null);
        Task<bool> DeleteAsync(int id);
    }
}


using dippro_website_backEnd.DTOs.Convocatorias.ResumeSubmissions;
using Microsoft.AspNetCore.Http;

namespace dippro_website_backEnd.Services.Interfaces.Convocatorias.ResumeSubmissions
{
    public interface IResumeSubmissionService
    {
        Task<List<ResumeSubmissionResponseDTO>> GetAllAsync(int? convocatoriaId = null);
        Task<ResumeSubmissionResponseDTO?> GetByIdAsync(int id);
        Task<ResumeSubmissionResponseDTO> CreateAsync(ResumeSubmissionCreateDTO dto, IFormFile resumeFile);
        Task<ResumeSubmissionResponseDTO?> UpdateAsync(int id, ResumeSubmissionUpdateDTO dto, IFormFile? resumeFile);
        Task<bool> DeleteAsync(int id);
        Task<byte[]> ExportByConvocatoriaAsync(int convocatoriaId);
    }
}


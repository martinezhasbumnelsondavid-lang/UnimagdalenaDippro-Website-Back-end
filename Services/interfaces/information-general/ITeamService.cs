using dippro_website_backEnd.DTOs.information_general;

namespace dippro_website_backEnd.Services.Interfaces
{
    public interface ITeamService
    {
        Task<List<TeamMemberResponseDTO>> GetAllAsync();
        Task<TeamMemberResponseDTO?> GetByIdAsync(int id);
        Task<TeamMemberResponseDTO> CreateAsync(TeamMemberCreateDTO dto, IFormFile? imageFile);
        Task<TeamMemberResponseDTO?> UpdateAsync(int id, TeamMemberUpdateDTO dto, IFormFile? imageFile);
        Task<bool> DeleteAsync(int id);
    }
}



using dippro_website_backEnd.DTOs;

public interface IAcademicProgramService
{
    Task<List<AcademicProgramResponseDTO>> GetAllAsync();
    Task<AcademicProgramResponseDTO?> GetByIdAsync(int id);

    Task<AcademicProgramResponseDTO> CreateAsync(AcademicProgramCreateDTO dto);
    Task<AcademicProgramResponseDTO> UpdateAsync(int id, AcademicProgramUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}
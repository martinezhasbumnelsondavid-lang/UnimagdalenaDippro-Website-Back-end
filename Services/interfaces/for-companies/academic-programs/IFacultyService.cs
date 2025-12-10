using dippro_website_backEnd.DTOs;

public interface IFacultyService
{
    Task<List<FacultyResponseDTO>> GetAllAsync();
    Task<FacultyResponseDTO?> GetByIdAsync(int id);

    Task<FacultyResponseDTO> CreateAsync(FacultyCreateDTO dto);
    Task<FacultyResponseDTO> UpdateAsync(int id, FacultyUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}
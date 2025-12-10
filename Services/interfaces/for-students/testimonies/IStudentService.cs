using dippro_website_backEnd.DTOs;

public interface IStudentService
{
    Task<List<StudentDTO>> GetAllAsync();
    Task<StudentDTO?> GetByIdAsync(int id);
    Task<StudentDTO> CreateAsync(StudentCreateDTO dto);
    Task<StudentDTO> UpdateAsync(int id, StudentUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<StudentDTO> UpdateProfileImageAsync(int id, string profileImageUrl);
}


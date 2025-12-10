using dippro_website_backEnd.DTOs;

public interface IStudentTestimonyService
{
    Task<List<StudentTestimonyResponseDTO>> GetAllAsync();
    Task<StudentTestimonyResponseDTO?> GetByIdAsync(int id);
    Task<StudentTestimonyResponseDTO> CreateAsync(StudentTestimonyCreateDTO dto);
    Task<StudentTestimonyResponseDTO> UpdateAsync(int id, StudentTestimonyUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}


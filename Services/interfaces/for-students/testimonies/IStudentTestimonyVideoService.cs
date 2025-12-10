using dippro_website_backEnd.DTOs;

public interface IStudentTestimonyVideoService
{
    Task<List<StudentTestimonyVideoDTO>> GetAllByTestimonyIdAsync(int testimonyId);
    Task<StudentTestimonyVideoDTO?> GetByIdAsync(int id);
    Task<StudentTestimonyVideoDTO> CreateAsync(int testimonyId, StudentTestimonyVideoCreateDTO dto);
    Task<StudentTestimonyVideoDTO> UpdateAsync(int id, StudentTestimonyVideoCreateDTO dto);
    Task<bool> DeleteAsync(int id);
}


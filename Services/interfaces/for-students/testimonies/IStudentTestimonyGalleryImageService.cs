using dippro_website_backEnd.DTOs;

public interface IStudentTestimonyGalleryImageService
{
    Task<List<StudentTestimonyGalleryImageDTO>> GetAllByTestimonyIdAsync(int testimonyId);
    Task<StudentTestimonyGalleryImageDTO?> GetByIdAsync(int id);
    Task<StudentTestimonyGalleryImageDTO> CreateAsync(int testimonyId, string imageUrl, int order = 0);
    Task<StudentTestimonyGalleryImageDTO> UpdateAsync(int id, string? imageUrl = null, int? order = null);
    Task<bool> DeleteAsync(int id);
}


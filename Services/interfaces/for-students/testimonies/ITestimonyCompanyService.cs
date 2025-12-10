using dippro_website_backEnd.DTOs;

public interface ITestimonyCompanyService
{
    Task<List<TestimonyCompanyDTO>> GetAllAsync();
    Task<TestimonyCompanyDTO?> GetByIdAsync(int id);
    Task<TestimonyCompanyDTO> CreateAsync(TestimonyCompanyCreateDTO dto);
    Task<TestimonyCompanyDTO> UpdateAsync(int id, TestimonyCompanyUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}


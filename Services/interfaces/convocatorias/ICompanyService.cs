using dippro_website_backEnd.DTOs;

public interface ICompanyService
{
    Task<List<CompanyDTO>> GetAllAsync();
    Task<CompanyDTO?> GetByIdAsync(int id);
    Task<CompanyDTO> CreateAsync(CompanyCreateDTO dto);
    Task<CompanyDTO> UpdateAsync(int id, CompanyUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}


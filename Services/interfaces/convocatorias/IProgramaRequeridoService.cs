using dippro_website_backEnd.DTOs;

public interface IProgramaRequeridoService
{
    Task<List<ProgramaRequeridoDTO>> GetAllAsync();
    Task<ProgramaRequeridoDTO?> GetByIdAsync(int id);
    Task<ProgramaRequeridoDTO> CreateAsync(ProgramaRequeridoCreateDTO dto);
    Task<ProgramaRequeridoDTO> UpdateAsync(int id, ProgramaRequeridoUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}


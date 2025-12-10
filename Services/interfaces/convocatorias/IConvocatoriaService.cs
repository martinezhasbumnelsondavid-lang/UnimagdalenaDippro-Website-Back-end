using dippro_website_backEnd.DTOs;

public interface IConvocatoriaService
{
    Task<List<ConvocatoriaResponseDTO>> GetAllAsync();
    Task<ConvocatoriaResponseDTO?> GetByIdAsync(int id);
    Task<ConvocatoriaResponseDTO> CreateAsync(ConvocatoriaCreateDTO dto);
    Task<ConvocatoriaResponseDTO> UpdateAsync(int id, ConvocatoriaUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
    Task<int> UpdateExpiredConvocatoriasAsync();
}


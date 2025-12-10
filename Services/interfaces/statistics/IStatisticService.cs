using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Services.Interfaces
{
    public interface IStatisticService
    {
        Task<StatisticsResponseDTO> GetStatisticsByTypeAsync(StatisticType type);
        Task<StatisticItemDTO?> GetStatisticItemAsync(StatisticType type, string key);
        Task<StatisticItemDTO> CreateOrUpdateStatisticAsync(StatisticCreateDTO dto);
        Task<bool> DeleteStatisticAsync(StatisticType type, string key);
        
        Task<GeneralStatisticsResponseDTO> GetGeneralStatisticsAsync();
        Task<GeneralStatisticsResponseDTO> UpdateGeneralStatisticsAsync(GeneralStatisticsResponseDTO dto);
        
        Task<EmployabilityStatisticsResponseDTO> GetEmployabilityStatisticsAsync();
        Task<EmployabilityStatisticsResponseDTO> UpdateEmployabilityStatisticsAsync(EmployabilityStatisticsResponseDTO dto);
        
        Task<CallStatisticsResponseDTO> GetCallStatisticsAsync();
        Task<CallStatisticsResponseDTO> UpdateCallStatisticsAsync(CallStatisticsResponseDTO dto);
    }
}


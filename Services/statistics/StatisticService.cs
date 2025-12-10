using AutoMapper;
using Microsoft.EntityFrameworkCore;
using dippro_website_backEnd.Data;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.Services.Interfaces;

namespace dippro_website_backEnd.Services
{
    public class StatisticService : IStatisticService
    {
        private readonly SliderDbContext _context;
        private readonly IMapper _mapper;

        public StatisticService(SliderDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }
        
        public async Task<StatisticsResponseDTO> GetStatisticsByTypeAsync(StatisticType type)
        {
            var statistics = await _context.Statistics
                .AsNoTracking()
                .Where(s => s.Type == type)
                .ToListAsync();

            var dto = new StatisticsResponseDTO
            {
                Id = 1,
                Type = type,
                Values = statistics.ToDictionary(s => s.Key, s => s.Value)
            };

            return dto;
        }

        public async Task<StatisticItemDTO?> GetStatisticItemAsync(StatisticType type, string key)
        {
            var statistic = await _context.Statistics
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Type == type && s.Key == key);

            return statistic == null ? null : _mapper.Map<StatisticItemDTO>(statistic);
        }

        public async Task<StatisticItemDTO> CreateOrUpdateStatisticAsync(StatisticCreateDTO dto)
        {
            var existing = await _context.Statistics
                .FirstOrDefaultAsync(s => s.Type == dto.Type && s.Key == dto.Key);

            if (existing != null)
            {
                existing.Value = dto.Value;
                existing.DisplayName = dto.DisplayName;
                existing.UpdatedAt = DateTime.UtcNow;
            }
            else
            {
                var newStatistic = _mapper.Map<Statistic>(dto);
                _context.Statistics.Add(newStatistic);
                await _context.SaveChangesAsync();
                return _mapper.Map<StatisticItemDTO>(newStatistic);
            }

            await _context.SaveChangesAsync();
            return _mapper.Map<StatisticItemDTO>(existing);
        }

        public async Task<bool> DeleteStatisticAsync(StatisticType type, string key)
        {
            var statistic = await _context.Statistics
                .FirstOrDefaultAsync(s => s.Type == type && s.Key == key);

            if (statistic == null)
                return false;

            _context.Statistics.Remove(statistic);
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<GeneralStatisticsResponseDTO> GetGeneralStatisticsAsync()
        {
            var statistics = await _context.Statistics
                .AsNoTracking()
                .Where(s => s.Type == StatisticType.General)
                .ToListAsync();

            return _mapper.Map<GeneralStatisticsResponseDTO>(statistics);
        }

        public async Task<GeneralStatisticsResponseDTO> UpdateGeneralStatisticsAsync(GeneralStatisticsResponseDTO dto)
        {
            var keysToUpdate = new Dictionary<string, string>
            {
                { "EmpresasAliadas", dto.EmpresasAliadas },
                { "TasaExito", dto.TasaExito },
                { "EstudiantesAnio", dto.EstudiantesAnio },
                { "VinculacionLaboral", dto.VinculacionLaboral }
            };

            foreach (var kvp in keysToUpdate)
            {
                var existing = await _context.Statistics
                    .FirstOrDefaultAsync(s => s.Type == StatisticType.General && s.Key == kvp.Key);

                if (existing != null)
                {
                    existing.Value = kvp.Value;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    var newStatistic = new Statistic
                    {
                        Type = StatisticType.General,
                        Key = kvp.Key,
                        Value = kvp.Value,
                        DisplayName = kvp.Key,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Statistics.Add(newStatistic);
                }
            }

            await _context.SaveChangesAsync();
            return await GetGeneralStatisticsAsync();
        }

        public async Task<EmployabilityStatisticsResponseDTO> GetEmployabilityStatisticsAsync()
        {
            var statistics = await _context.Statistics
                .AsNoTracking()
                .Where(s => s.Type == StatisticType.Employability)
                .ToListAsync();

            return _mapper.Map<EmployabilityStatisticsResponseDTO>(statistics);
        }

        public async Task<EmployabilityStatisticsResponseDTO> UpdateEmployabilityStatisticsAsync(EmployabilityStatisticsResponseDTO dto)
        {
            var keysToUpdate = new Dictionary<string, string>
            {
                { "EmpresasAliadas", dto.EmpresasAliadas },
                { "Empleabilidad", dto.Empleabilidad },
                { "EstudiantesEnPracticas", dto.EstudiantesEnPracticas },
                { "SatisfaccionPromedio", dto.SatisfaccionPromedio }
            };

            foreach (var kvp in keysToUpdate)
            {
                var existing = await _context.Statistics
                    .FirstOrDefaultAsync(s => s.Type == StatisticType.Employability && s.Key == kvp.Key);

                if (existing != null)
                {
                    existing.Value = kvp.Value;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    var newStatistic = new Statistic
                    {
                        Type = StatisticType.Employability,
                        Key = kvp.Key,
                        Value = kvp.Value,
                        DisplayName = kvp.Key,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Statistics.Add(newStatistic);
                }
            }

            await _context.SaveChangesAsync();
            return await GetEmployabilityStatisticsAsync();
        }

        public async Task<CallStatisticsResponseDTO> GetCallStatisticsAsync()
        {
            var statistics = await _context.Statistics
                .AsNoTracking()
                .Where(s => s.Type == StatisticType.Call)
                .ToListAsync();

            return _mapper.Map<CallStatisticsResponseDTO>(statistics);
        }

        public async Task<CallStatisticsResponseDTO> UpdateCallStatisticsAsync(CallStatisticsResponseDTO dto)
        {
            var keysToUpdate = new Dictionary<string, string>
            {
                { "EmpresasAliadas", dto.EmpresasAliadas },
                { "EstudiantesEnPractica", dto.EstudiantesEnPractica }
            };

            foreach (var kvp in keysToUpdate)
            {
                var existing = await _context.Statistics
                    .FirstOrDefaultAsync(s => s.Type == StatisticType.Call && s.Key == kvp.Key);

                if (existing != null)
                {
                    existing.Value = kvp.Value;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    var newStatistic = new Statistic
                    {
                        Type = StatisticType.Call,
                        Key = kvp.Key,
                        Value = kvp.Value,
                        DisplayName = kvp.Key,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Statistics.Add(newStatistic);
                }
            }

            await _context.SaveChangesAsync();
            return await GetCallStatisticsAsync();
        }
    }
}


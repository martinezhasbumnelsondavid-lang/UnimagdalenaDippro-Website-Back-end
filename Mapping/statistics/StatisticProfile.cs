using AutoMapper;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Mapping.Statistics
{
    public class StatisticProfile : Profile
    {
        public StatisticProfile()
        {
            CreateMap<Statistic, StatisticItemDTO>();
            
            CreateMap<StatisticCreateDTO, Statistic>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<StatisticUpdateDTO, Statistic>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.Key, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            
            CreateMap<List<Statistic>, GeneralStatisticsResponseDTO>()
                .ConvertUsing((stats, dest, context) =>
                {
                    var dto = new GeneralStatisticsResponseDTO { Id = 1 };
                    if (stats == null || stats.Count == 0)
                        return dto;
                    
                    var dict = stats.ToDictionary(s => s.Key, s => s.Value);
                    dto.EmpresasAliadas = dict.GetValueOrDefault("EmpresasAliadas", "");
                    dto.TasaExito = dict.GetValueOrDefault("TasaExito", "");
                    dto.EstudiantesAnio = dict.GetValueOrDefault("EstudiantesAnio", "");
                    dto.VinculacionLaboral = dict.GetValueOrDefault("VinculacionLaboral", "");
                    return dto;
                });
            
            CreateMap<List<Statistic>, EmployabilityStatisticsResponseDTO>()
                .ConvertUsing((stats, dest, context) =>
                {
                    var dto = new EmployabilityStatisticsResponseDTO { Id = 1 };
                    if (stats == null || stats.Count == 0)
                        return dto;
                    
                    var dict = stats.ToDictionary(s => s.Key, s => s.Value);
                    dto.EmpresasAliadas = dict.GetValueOrDefault("EmpresasAliadas", "");
                    dto.Empleabilidad = dict.GetValueOrDefault("Empleabilidad", "");
                    dto.EstudiantesEnPracticas = dict.GetValueOrDefault("EstudiantesEnPracticas", "");
                    dto.SatisfaccionPromedio = dict.GetValueOrDefault("SatisfaccionPromedio", "");
                    return dto;
                });
            
            CreateMap<List<Statistic>, CallStatisticsResponseDTO>()
                .ConvertUsing((stats, dest, context) =>
                {
                    var dto = new CallStatisticsResponseDTO { Id = 1 };
                    if (stats == null || stats.Count == 0)
                        return dto;
                    
                    var dict = stats.ToDictionary(s => s.Key, s => s.Value);
                    dto.EmpresasAliadas = dict.GetValueOrDefault("EmpresasAliadas", "");
                    dto.EstudiantesEnPractica = dict.GetValueOrDefault("EstudiantesEnPractica", "");
                    return dto;
                });
        }
    }
}


using AutoMapper;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Mapping.Convocatorias
{
    public class ConvocatoriaProfile : Profile
    {
        public ConvocatoriaProfile()
        {
            // Company
            CreateMap<CompanyCreateDTO, Company>();
            CreateMap<CompanyUpdateDTO, Company>();
            CreateMap<Company, CompanyDTO>();
            
            // ProgramaRequerido
            CreateMap<ProgramaRequeridoCreateDTO, ProgramaRequerido>();
            CreateMap<ProgramaRequeridoUpdateDTO, ProgramaRequerido>();
            CreateMap<ProgramaRequerido, ProgramaRequeridoDTO>();
            
            // ConvocatoriaRequirement
            CreateMap<ConvocatoriaRequirementCreateDTO, ConvocatoriaRequirement>();
            CreateMap<ConvocatoriaRequirement, ConvocatoriaRequirementDTO>();
            
            // ConvocatoriaActividad
            CreateMap<ConvocatoriaActividadCreateDTO, ConvocatoriaActividad>();
            CreateMap<ConvocatoriaActividad, ConvocatoriaActividadDTO>();
            
            // ConvocatoriaRequisitoVacante
            CreateMap<ConvocatoriaRequisitoVacanteCreateDTO, ConvocatoriaRequisitoVacante>();
            CreateMap<ConvocatoriaRequisitoVacante, ConvocatoriaRequisitoVacanteDTO>();
            
            // ConvocatoriaPasoPostulacion
            CreateMap<ConvocatoriaPasoPostulacionCreateDTO, ConvocatoriaPasoPostulacion>();
            CreateMap<ConvocatoriaPasoPostulacion, ConvocatoriaPasoPostulacionDTO>();
            
            // Convocatoria
            CreateMap<ConvocatoriaCreateDTO, Convocatoria>()
                .ForMember(dest => dest.Requirements,
                    opt => opt.MapFrom(src => src.Requirements))
                .ForMember(dest => dest.Actividades,
                    opt => opt.MapFrom(src => src.Actividades))
                .ForMember(dest => dest.RequisitosVacante,
                    opt => opt.MapFrom(src => src.RequisitosVacante))
                .ForMember(dest => dest.PasosPostulacion,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.ConvocatoriaProgramas,
                    opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt,
                    opt => opt.Ignore());

            CreateMap<ConvocatoriaUpdateDTO, Convocatoria>()
                .ForMember(dest => dest.Requirements,
                    opt => opt.MapFrom(src => src.Requirements))
                .ForMember(dest => dest.Actividades,
                    opt => opt.MapFrom(src => src.Actividades))
                .ForMember(dest => dest.RequisitosVacante,
                    opt => opt.MapFrom(src => src.RequisitosVacante))
                .ForMember(dest => dest.PasosPostulacion,
                    opt => opt.Ignore())
                .ForMember(dest => dest.ConvocatoriaProgramas,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore());

            CreateMap<Convocatoria, ConvocatoriaResponseDTO>()
                .ForMember(dest => dest.Company,
                    opt => opt.MapFrom(src => src.Company))
                .ForMember(dest => dest.Requirements,
                    opt => opt.MapFrom(src => src.Requirements.OrderBy(r => r.Order)))
                .ForMember(dest => dest.Actividades,
                    opt => opt.MapFrom(src => src.Actividades.OrderBy(a => a.Order)))
                .ForMember(dest => dest.RequisitosVacante,
                    opt => opt.MapFrom(src => src.RequisitosVacante.OrderBy(r => r.Order)))
                .ForMember(dest => dest.PasosPostulacion,
                    opt => opt.MapFrom(src => src.PasosPostulacion.OrderBy(p => p.Order)))
                .ForMember(dest => dest.ProgramasRequeridos,
                    opt => opt.MapFrom(src => src.ConvocatoriaProgramas.Select(cp => cp.ProgramaRequerido).OrderBy(p => p.Name)));
        }
    }
}


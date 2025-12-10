using AutoMapper;
using dippro_website_backEnd.DTOs.Convocatorias.ResumeSubmissions;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.Convocatorias.ResumeSubmissions
{
    public class ResumeSubmissionProfile : Profile
    {
        public ResumeSubmissionProfile()
        {
            CreateMap<ResumeSubmission, ResumeSubmissionResponseDTO>()
                .ForMember(dest => dest.Convocatoria, opt => opt.MapFrom(src => src.Convocatoria != null ? new ConvocatoriaBasicInfoDTO
                {
                    Id = src.Convocatoria.Id,
                    Title = src.Convocatoria.Title
                } : null));
            
            CreateMap<ResumeSubmissionCreateDTO, ResumeSubmission>()
                .ForMember(dest => dest.ResumeFilePath, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Convocatoria, opt => opt.Ignore());
            
            CreateMap<ResumeSubmissionUpdateDTO, ResumeSubmission>()
                .ForMember(dest => dest.ResumeFilePath, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.ConvocatoriaId, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Convocatoria, opt => opt.Ignore());
        }
    }
}


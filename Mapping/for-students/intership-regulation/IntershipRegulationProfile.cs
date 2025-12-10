using AutoMapper;
using dippro_website_backEnd.DTOs.ForStudents.IntershipRegulations;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.ForStudents.IntershipRegulation
{
    public class IntershipRegulationProfile : Profile
    {
        public IntershipRegulationProfile()
        {
            CreateMap<Models.IntershipRegulation, IntershipRegulationResponseDTO>();
            
            CreateMap<IntershipRegulationCreateDTO, Models.IntershipRegulation>()
                .ForMember(dest => dest.FilePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            
            CreateMap<IntershipRegulationUpdateDTO, Models.IntershipRegulation>()
                .ForMember(dest => dest.FilePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}


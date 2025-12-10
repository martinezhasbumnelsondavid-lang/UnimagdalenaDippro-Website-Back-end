using AutoMapper;
using dippro_website_backEnd.DTOs.ForCompanies.TutorGuide;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.ForCompanies.TutorGuide
{
    public class TutorGuideProfile : Profile
    {
        public TutorGuideProfile()
        {
            CreateMap<TutorGuideResource, TutorGuideResourceResponseDTO>();
            
            CreateMap<TutorGuideDocumentCreateDTO, TutorGuideResource>()
                .ForMember(dest => dest.ResourceType, opt => opt.MapFrom(src => ResourceType.Document))
                .ForMember(dest => dest.FilePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<TutorGuideDocumentUpdateDTO, TutorGuideResource>()
                .ForMember(dest => dest.ResourceType, opt => opt.Ignore()) 
                .ForMember(dest => dest.FilePath, opt => opt.Ignore()) 
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<TutorGuideVideoCreateDTO, TutorGuideResource>()
                .ForMember(dest => dest.ResourceType, opt => opt.MapFrom(src => ResourceType.Video))
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.IconName, opt => opt.Ignore())
                .ForMember(dest => dest.FilePath, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<TutorGuideVideoUpdateDTO, TutorGuideResource>()
                .ForMember(dest => dest.ResourceType, opt => opt.Ignore()) 
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.IconName, opt => opt.Ignore())
                .ForMember(dest => dest.FilePath, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }
    }
}



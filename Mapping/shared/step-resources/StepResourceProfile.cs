using AutoMapper;
using dippro_website_backEnd.DTOs.Shared.StepResources;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.Shared.StepResources
{
    public class StepResourceProfile : Profile
    {
        public StepResourceProfile()
        {
            CreateMap<StepResourceDetail, StepResourceDetailResponseDTO>();
            
            CreateMap<StepResource, StepResourceResponseDTO>()
                .ForMember(dest => dest.Detail, opt => opt.MapFrom(src => src.Detail));
            
            CreateMap<StepResourceCreateDTO, StepResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Detail, opt => opt.Ignore()); 
            
            CreateMap<StepResourceUpdateDTO, StepResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Detail, opt => opt.Ignore()); 
            
            CreateMap<StepResourceDetailCreateDTO, StepResourceDetail>()
                .ForMember(dest => dest.StepResourceId, opt => opt.Ignore())
                .ForMember(dest => dest.StepResource, opt => opt.Ignore());
            
            CreateMap<StepResourceDetailUpdateDTO, StepResourceDetail>()
                .ForMember(dest => dest.StepResourceId, opt => opt.Ignore())
                .ForMember(dest => dest.StepResource, opt => opt.Ignore());
        }
    }
}


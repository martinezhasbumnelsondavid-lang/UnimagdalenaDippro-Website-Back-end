using AutoMapper;
using dippro_website_backEnd.DTOs.Shared.HeroImages;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.Shared.HeroImages
{
    public class HeroImageProfile : Profile
    {
        public HeroImageProfile()
        {
            CreateMap<HeroImage, HeroImageResponseDTO>();

            CreateMap<HeroImageCreateDTO, HeroImage>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<HeroImageUpdateDTO, HeroImage>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}


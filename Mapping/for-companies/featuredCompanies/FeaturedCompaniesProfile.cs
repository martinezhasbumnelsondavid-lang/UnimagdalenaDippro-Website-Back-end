using AutoMapper;
using dippro_website_backEnd.DTOs.ForCompanies.FeaturedCompanies;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.ForCompanies.FeaturedCompanies
{
    public class FeaturedCompaniesProfile : Profile
    {
        public FeaturedCompaniesProfile()
        {
            // Periods
            CreateMap<FeaturedPeriod, FeaturedPeriodResponseDTO>();
            CreateMap<FeaturedPeriodCreateDTO, FeaturedPeriod>()
                .ForMember(dest => dest.IsActive, opt => opt.MapFrom(_ => false));
            CreateMap<FeaturedPeriodUpdateDTO, FeaturedPeriod>();

            // Ally companies
            CreateMap<AllyCompany, AllyCompanyResponseDTO>();
            CreateMap<AllyCompanyCreateDTO, AllyCompany>()
                .ForMember(dest => dest.LogoUrl, opt => opt.Ignore());
            CreateMap<AllyCompanyUpdateDTO, AllyCompany>()
                .ForMember(dest => dest.LogoUrl, opt => opt.Ignore());
            
            CreateMap<FeaturedPeriodTopCompany, FeaturedTopCompanyPublicDTO>()
                .ForMember(dest => dest.PeriodId, opt => opt.MapFrom(src => src.FeaturedPeriodId))
                .ForMember(dest => dest.PeriodName, opt => opt.MapFrom(src => src.FeaturedPeriod.Name))
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.AllyCompanyId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.AllyCompany.Name))
                .ForMember(dest => dest.LogoUrl, opt => opt.MapFrom(src => src.AllyCompany.LogoUrl));

            CreateMap<FeaturedPeriodCompany, FeaturedCompanyPublicDTO>()
                .ForMember(dest => dest.CompanyId, opt => opt.MapFrom(src => src.AllyCompanyId))
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.AllyCompany.Name))
                .ForMember(dest => dest.LogoUrl, opt => opt.MapFrom(src => src.AllyCompany.LogoUrl));
        }
    }
}



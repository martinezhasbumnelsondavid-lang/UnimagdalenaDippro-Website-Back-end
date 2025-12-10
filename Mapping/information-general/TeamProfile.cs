using AutoMapper;
using dippro_website_backEnd.DTOs.information_general;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.information_general
{
    public class TeamProfile : Profile
    {
        public TeamProfile()
        {
            CreateMap<TeamMember, TeamMemberResponseDTO>().ReverseMap();
            CreateMap<TeamMemberCreateDTO, TeamMember>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore());
            CreateMap<TeamMemberUpdateDTO, TeamMember>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore());
        }
    }
}



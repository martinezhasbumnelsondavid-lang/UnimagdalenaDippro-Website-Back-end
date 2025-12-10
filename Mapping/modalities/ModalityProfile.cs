using AutoMapper;
using dippro_website_backEnd.DTOs;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.modalities
{
    public class ModalityProfile : Profile
    {
        public ModalityProfile()
        {
            CreateMap<ModalityRequirement, ModalityRequirementItemDTO>().ReverseMap();

            CreateMap<Modality, ModalityResponseDTO>()
                .ForMember(dest => dest.Requirements, opt => opt.MapFrom(src => src.Requirements));

            CreateMap<ModalityCreateDTO, Modality>()
                .ForMember(dest => dest.Requirements, opt => opt.Ignore());

            CreateMap<ModalityUpdateDTO, Modality>()
                .ForMember(dest => dest.Requirements, opt => opt.Ignore());
        }
    }
}



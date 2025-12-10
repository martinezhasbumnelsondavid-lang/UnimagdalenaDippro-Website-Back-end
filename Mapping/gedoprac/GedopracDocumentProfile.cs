using AutoMapper;
using dippro_website_backEnd.DTOs.Gedoprac;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.Gedoprac
{
    public class GedopracDocumentProfile : Profile
    {
        public GedopracDocumentProfile()
        {
            CreateMap<GedopracDocumentResource, GedopracDocumentResourceResponseDTO>();
            
            CreateMap<GedopracDocumentResourceCreateDTO, GedopracDocumentResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<GedopracDocumentResourceUpdateDTO, GedopracDocumentResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.CardType, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }
    }
}


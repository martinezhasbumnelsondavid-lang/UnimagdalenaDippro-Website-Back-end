using AutoMapper;
using dippro_website_backEnd.DTOs.PrePracticas;
using dippro_website_backEnd.Models;

namespace dippro_website_backEnd.Mapping.PrePracticas
{
    public class PrePracticasResourceProfile : Profile
    {
        public PrePracticasResourceProfile()
        {
            // Video Resource Mappings
            CreateMap<PrePracticasVideoResource, PrePracticasVideoResourceResponseDTO>();
            
            CreateMap<PrePracticasVideoResourceCreateDTO, PrePracticasVideoResource>()
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<PrePracticasVideoResourceUpdateDTO, PrePracticasVideoResource>()
                .ForMember(dest => dest.VideoUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.ThumbnailUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // Document Resource Mappings
            CreateMap<PrePracticasDocumentResource, PrePracticasDocumentResourceResponseDTO>();
            
            CreateMap<PrePracticasDocumentResourceCreateDTO, PrePracticasDocumentResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<PrePracticasDocumentResourceUpdateDTO, PrePracticasDocumentResource>()
                .ForMember(dest => dest.FileUrl, opt => opt.Ignore()) 
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
        }
    }
}


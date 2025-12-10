using AutoMapper;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Mapping.Calendar
{
    public class CalendarProfile : Profile
    {
        public CalendarProfile()
        {
            // CalendarEvent Mappings
            CreateMap<CalendarEvent, CalendarEventResponseDTO>();
            
            CreateMap<CalendarEventCreateDTO, CalendarEvent>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<CalendarEventUpdateDTO, CalendarEvent>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            
            // AcademicDate Mappings
            CreateMap<AcademicDate, AcademicDateResponseDTO>();
            
            CreateMap<AcademicDateCreateDTO, AcademicDate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());
            
            CreateMap<AcademicDateUpdateDTO, AcademicDate>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Type, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
        }
    }
}


using AutoMapper;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace  dippro_website_backEnd.Mapping.ForCompanies.AcademicPrograms
{
    public class AcademicProgramProfile : Profile
{
    public AcademicProgramProfile()
    {
        // Faculty
        CreateMap<FacultyCreateDTO, Faculty>();
        CreateMap<FacultyUpdateDTO, Faculty>();
        CreateMap<Faculty, FacultyResponseDTO>();
        
        // Accreditation
        CreateMap<AccreditationCreateDTO, Accreditation>();
        CreateMap<AccreditationUpdateDTO, Accreditation>();
        CreateMap<Accreditation, AccreditationResponseDTO>();
        
        // QualifiedRegistry
        CreateMap<QualifiedRegistryCreateDTO, QualifiedRegistry>();
        CreateMap<QualifiedRegistryUpdateDTO, QualifiedRegistry>();
        CreateMap<QualifiedRegistry, QualifiedRegistryResponseDTO>();
        
        // OccupationalArea
        CreateMap<OccupationalAreaCreateDTO, OccupationalArea>();
        CreateMap<OccupationalAreaUpdateDTO, OccupationalArea>();
        CreateMap<OccupationalArea, OccupationalAreaResponseDTO>();
        
        // LearningOutcome
        CreateMap<LearningOutcomeCreateDTO, LearningOutcome>();
        CreateMap<LearningOutcomeUpdateDTO, LearningOutcome>();
        CreateMap<LearningOutcome, LearningOutcomeResponseDTO>();
        
        // ContactInfo
        CreateMap<ContactInfoCreateDTO, ContactInfo>();
        CreateMap<ContactInfoUpdateDTO, ContactInfo>();
        CreateMap<ContactInfo, ContactInfoResponseDTO>();
        
        // AcademicProgram
        CreateMap<AcademicProgramCreateDTO, AcademicProgram>()
            .ForMember(dest => dest.Accreditations,
                opt => opt.MapFrom(src => src.Accreditations))
            .ForMember(dest => dest.QualifiedRegistry,
                opt => opt.MapFrom(src => src.QualifiedRegistry))
            .ForMember(dest => dest.OccupationalProfile,
                opt => opt.MapFrom(src => src.OccupationalProfile))
            .ForMember(dest => dest.LearningOutcomes,
                opt => opt.MapFrom(src => src.LearningOutcomes))
            .ForMember(dest => dest.Contact,
                opt => opt.MapFrom(src => src.Contact));

        CreateMap<AcademicProgramUpdateDTO, AcademicProgram>()
            .ForMember(dest => dest.Accreditations,
                opt => opt.MapFrom(src => src.Accreditations))
            .ForMember(dest => dest.QualifiedRegistry,
                opt => opt.MapFrom(src => src.QualifiedRegistry))
            .ForMember(dest => dest.OccupationalProfile,
                opt => opt.MapFrom(src => src.OccupationalProfile))
            .ForMember(dest => dest.LearningOutcomes,
                opt => opt.MapFrom(src => src.LearningOutcomes))
            .ForMember(dest => dest.Contact,
                opt => opt.MapFrom(src => src.Contact));

        CreateMap<AcademicProgram, AcademicProgramResponseDTO>()
            .ForMember(dest => dest.Faculty,
                opt => opt.MapFrom(src => src.Faculty))
            .ForMember(dest => dest.Accreditations,
                opt => opt.MapFrom(src => src.Accreditations))
            .ForMember(dest => dest.QualifiedRegistry,
                opt => opt.MapFrom(src => src.QualifiedRegistry))
            .ForMember(dest => dest.OccupationalProfile,
                opt => opt.MapFrom(src => src.OccupationalProfile))
            .ForMember(dest => dest.LearningOutcomes,
                opt => opt.MapFrom(src => src.LearningOutcomes))
            .ForMember(dest => dest.Contact,
                opt => opt.MapFrom(src => src.Contact));
    }
}
}

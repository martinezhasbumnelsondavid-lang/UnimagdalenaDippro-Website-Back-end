using AutoMapper;
using dippro_website_backEnd.Models;
using dippro_website_backEnd.DTOs;

namespace dippro_website_backEnd.Mapping.ForStudents.Testimonies
{
    public class StudentTestimonyProfile : Profile
    {
        public StudentTestimonyProfile()
        {
            // TestimonyCompany
            CreateMap<TestimonyCompanyCreateDTO, TestimonyCompany>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Testimonies,
                    opt => opt.Ignore());

            CreateMap<TestimonyCompanyUpdateDTO, TestimonyCompany>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Testimonies,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore());

            CreateMap<TestimonyCompany, TestimonyCompanyDTO>();
            
            // Student
            CreateMap<StudentCreateDTO, Student>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Testimonies,
                    opt => opt.Ignore());

            CreateMap<StudentUpdateDTO, Student>()
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Testimonies,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore());

            CreateMap<Student, StudentDTO>();
            
            // StudentTestimonyVideo
            CreateMap<StudentTestimonyVideoCreateDTO, StudentTestimonyVideo>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimonyId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimony,
                    opt => opt.Ignore());

            CreateMap<StudentTestimonyVideo, StudentTestimonyVideoDTO>();
            
            // StudentTestimonyGalleryImage
            CreateMap<StudentTestimonyGalleryImageCreateDTO, StudentTestimonyGalleryImage>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimonyId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimony,
                    opt => opt.Ignore());

            CreateMap<StudentTestimonyGalleryImage, StudentTestimonyGalleryImageDTO>();
            
            // StudentTestimonyAchievement
            CreateMap<StudentTestimonyAchievementCreateDTO, StudentTestimonyAchievement>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimonyId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimony,
                    opt => opt.Ignore());

            CreateMap<StudentTestimonyAchievement, StudentTestimonyAchievementDTO>();
            
            // StudentTestimonyRecommendation
            CreateMap<StudentTestimonyRecommendationCreateDTO, StudentTestimonyRecommendation>()
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimonyId,
                    opt => opt.Ignore())
                .ForMember(dest => dest.StudentTestimony,
                    opt => opt.Ignore());

            CreateMap<StudentTestimonyRecommendation, StudentTestimonyRecommendationDTO>();
            
            // StudentTestimony
            CreateMap<StudentTestimonyCreateDTO, StudentTestimony>()
                .ForMember(dest => dest.Videos,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.GalleryImages,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Achievements,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Recommendations,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Student,
                    opt => opt.Ignore())
                .ForMember(dest => dest.ProgramaRequerido,
                    opt => opt.Ignore())
                .ForMember(dest => dest.TestimonyCompany,
                    opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.UpdatedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore());

            CreateMap<StudentTestimonyUpdateDTO, StudentTestimony>()
                .ForMember(dest => dest.Videos,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.GalleryImages,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Achievements,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Recommendations,
                    opt => opt.Ignore()) 
                .ForMember(dest => dest.Student,
                    opt => opt.Ignore())
                .ForMember(dest => dest.ProgramaRequerido,
                    opt => opt.Ignore())
                .ForMember(dest => dest.TestimonyCompany,
                    opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt,
                    opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt,
                    opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Id,
                    opt => opt.Ignore());

            CreateMap<StudentTestimony, StudentTestimonyResponseDTO>()
                .ForMember(dest => dest.Student,
                    opt => opt.MapFrom(src => src.Student))
                .ForMember(dest => dest.ProgramaRequerido,
                    opt => opt.MapFrom(src => src.ProgramaRequerido))
                .ForMember(dest => dest.TestimonyCompany,
                    opt => opt.MapFrom(src => src.TestimonyCompany))
                .ForMember(dest => dest.Videos,
                    opt => opt.MapFrom(src => src.Videos.OrderBy(v => v.Order)))
                .ForMember(dest => dest.GalleryImages,
                    opt => opt.MapFrom(src => src.GalleryImages.OrderBy(g => g.Order)))
                .ForMember(dest => dest.Achievements,
                    opt => opt.MapFrom(src => src.Achievements.OrderBy(a => a.Order)))
                .ForMember(dest => dest.Recommendations,
                    opt => opt.MapFrom(src => src.Recommendations.OrderBy(r => r.Order)));
        }
    }
}


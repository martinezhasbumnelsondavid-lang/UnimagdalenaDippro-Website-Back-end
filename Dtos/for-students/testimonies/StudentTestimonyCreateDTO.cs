using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.DTOs
{
    public class StudentTestimonyCreateDTO
    {
        [Required]
        public int StudentId { get; set; }

        [Required]
        public int ProgramaRequeridoId { get; set; }

        [Required]
        public int TestimonyCompanyId { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }

        [MaxLength(300)]
        public string? ShortText { get; set; }

        public string? FullText { get; set; }
        
        public List<StudentTestimonyVideoCreateDTO> Videos { get; set; } = new();
        public List<StudentTestimonyGalleryImageCreateDTO> GalleryImages { get; set; } = new();
        public List<StudentTestimonyAchievementCreateDTO> Achievements { get; set; } = new();
        public List<StudentTestimonyRecommendationCreateDTO> Recommendations { get; set; } = new();
    }
}


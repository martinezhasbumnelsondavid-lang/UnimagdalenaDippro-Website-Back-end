namespace dippro_website_backEnd.DTOs
{
    public class StudentTestimonyResponseDTO
    {
        public int Id { get; set; }
        public StudentDTO Student { get; set; } = null!;
        public ProgramaRequeridoDTO ProgramaRequerido { get; set; } = null!;
        public TestimonyCompanyDTO TestimonyCompany { get; set; } = null!;
        public string? Duration { get; set; }
        public string? ShortText { get; set; }
        public string? FullText { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        
        public List<StudentTestimonyVideoDTO> Videos { get; set; } = new();
        public List<StudentTestimonyGalleryImageDTO> GalleryImages { get; set; } = new();
        public List<StudentTestimonyAchievementDTO> Achievements { get; set; } = new();
        public List<StudentTestimonyRecommendationDTO> Recommendations { get; set; } = new();
    }
}


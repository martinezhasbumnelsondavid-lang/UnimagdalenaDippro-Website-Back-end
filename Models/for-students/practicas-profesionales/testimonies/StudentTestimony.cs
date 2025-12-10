using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dippro_website_backEnd.Models
{
    public class StudentTestimony
    {
        [Key]
        public int Id { get; set; }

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

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
        
        [ForeignKey("StudentId")]
        public Student Student { get; set; } = null!;

        [ForeignKey("ProgramaRequeridoId")]
        public ProgramaRequerido ProgramaRequerido { get; set; } = null!;

        [ForeignKey("TestimonyCompanyId")]
        public TestimonyCompany TestimonyCompany { get; set; } = null!;

        public ICollection<StudentTestimonyVideo> Videos { get; set; } = new List<StudentTestimonyVideo>();
        public ICollection<StudentTestimonyGalleryImage> GalleryImages { get; set; } = new List<StudentTestimonyGalleryImage>();
        public ICollection<StudentTestimonyAchievement> Achievements { get; set; } = new List<StudentTestimonyAchievement>();
        public ICollection<StudentTestimonyRecommendation> Recommendations { get; set; } = new List<StudentTestimonyRecommendation>();
    }
}


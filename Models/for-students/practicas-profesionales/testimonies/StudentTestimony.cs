using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class StudentTestimony
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Program { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Company { get; set; } = string.Empty;

        [MaxLength(150)]
        public string? Location { get; set; }

        [MaxLength(100)]
        public string? Duration { get; set; }

        [MaxLength(300)]
        public string? ShortText { get; set; }

        public string? FullText { get; set; }

        public string? Achievements { get; set; } 
        public string? Recommendations { get; set; }

        public string? LinkedinUrl { get; set; }
        public string? Email { get; set; }

        public string? CompanyWebsite { get; set; }
        
        public string? ProfileImageUrl { get; set; }
        
        public string? VideoUrl { get; set; }
        
        public string? VideoThumbnailUrl { get; set; }
        
        public string? GalleryImages { get; set; }
    }
}


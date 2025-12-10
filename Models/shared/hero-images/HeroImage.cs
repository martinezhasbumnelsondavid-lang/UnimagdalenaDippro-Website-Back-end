using System.ComponentModel.DataAnnotations;

namespace dippro_website_backEnd.Models
{
    public class HeroImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public HeroImageType Type { get; set; }

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Title { get; set; }
        
        public int? Order { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}

